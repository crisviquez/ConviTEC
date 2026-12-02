using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    // Resultado de decidir qué sede aporta cada producto de un pedido.
    // Sedes y DetallesPorSede son listas paralelas: DetallesPorSede[i] es lo que aporta Sedes[i].
    public class AsignacionProveedores
    {
        public bool Completa { get; set; }
        public string Motivo { get; set; }
        public ListaDinamica<DetallePedido> DetallesPedido { get; set; }
        public ListaDinamica<string> Sedes { get; set; }
        public ListaDinamica<ListaDinamica<DetallePedido>> DetallesPorSede { get; set; }

        public AsignacionProveedores()
        {
            Completa = false;
            Motivo = "";
            DetallesPedido = new ListaDinamica<DetallePedido>();
            Sedes = new ListaDinamica<string>();
            DetallesPorSede = new ListaDinamica<ListaDinamica<DetallePedido>>();
        }

        // Devuelve una lista vacía si la sede no aporta nada.
        public ListaDinamica<DetallePedido> ObtenerDetallesDe(string codigoSede)
        {
            int posicion = Sedes.BuscarIndice(codigoSede);
            if (posicion < 0)
            {
                return new ListaDinamica<DetallePedido>();
            }
            return DetallesPorSede.Obtener(posicion);
        }

        public void AgregarDetalle(string codigoSede, DetallePedido detalle)
        {
            int posicion = Sedes.BuscarIndice(codigoSede);
            if (posicion < 0)
            {
                Sedes.Agregar(codigoSede);
                DetallesPorSede.Agregar(new ListaDinamica<DetallePedido>());
                posicion = Sedes.Cantidad - 1;
            }
            DetallesPorSede.Obtener(posicion).Agregar(detalle);
        }
    }

    // Una sede candidata para surtir un producto. Se ordena de mayor a menor disponibilidad.
    public class OpcionProveedor : IComparable<OpcionProveedor>
    {
        public string CodigoSede { get; set; }
        public int Disponible { get; set; }

        public OpcionProveedor(string codigoSede, int disponible)
        {
            CodigoSede = codigoSede;
            Disponible = disponible;
        }

        public int CompareTo(OpcionProveedor otra)
        {
            if (otra == null)
            {
                return -1;
            }
            if (Disponible != otra.Disponible)
            {
                return otra.Disponible.CompareTo(Disponible);
            }
            return string.CompareOrdinal(CodigoSede, otra.CodigoSede);
        }
    }

    // Decide de qué sedes sale cada producto de un pedido:
    // primero la sede local y, si no alcanza, las demás sedes con más unidades disponibles.
    // Un mismo producto se puede repartir entre varias sedes.
    public class AsignadorProveedores
    {
        private string codigoSedeLocal;
        private InventarioLocal inventarioLocal;
        private InventarioGlobal inventarioGlobal;

        public AsignadorProveedores(string codigoSedeLocal, InventarioLocal inventarioLocal, InventarioGlobal inventarioGlobal)
        {
            if (codigoSedeLocal == null || codigoSedeLocal.Length == 0)
            {
                throw new ArgumentException("El código de sede no puede estar vacío.", "codigoSedeLocal");
            }
            if (inventarioLocal == null)
            {
                throw new ArgumentNullException("inventarioLocal");
            }
            if (inventarioGlobal == null)
            {
                throw new ArgumentNullException("inventarioGlobal");
            }
            this.codigoSedeLocal = codigoSedeLocal;
            this.inventarioLocal = inventarioLocal;
            this.inventarioGlobal = inventarioGlobal;
        }

        // Une los productos repetidos en un solo detalle y les pone el precio del catálogo.
        // Lanza ArgumentException si la lista está vacía, hay cantidades inválidas o productos inexistentes.
        public ListaDinamica<DetallePedido> NormalizarSolicitud(ListaDinamica<DetallePedido> solicitados)
        {
            if (solicitados == null || solicitados.EstaVacia() == true)
            {
                throw new ArgumentException("El pedido debe tener al menos un producto.", "solicitados");
            }

            ListaDinamica<DetallePedido> resultado = new ListaDinamica<DetallePedido>();
            TablaHash<DetallePedido> porCodigo = new TablaHash<DetallePedido>();

            for (int i = 0; i < solicitados.Cantidad; i++)
            {
                DetallePedido solicitado = solicitados.Obtener(i);
                if (solicitado == null || solicitado.CodigoProducto == null || solicitado.CodigoProducto.Trim().Length == 0)
                {
                    throw new ArgumentException("Hay un producto sin código en el pedido.", "solicitados");
                }
                if (solicitado.Cantidad <= 0)
                {
                    throw new ArgumentException("La cantidad de " + solicitado.CodigoProducto + " debe ser mayor que cero.", "solicitados");
                }

                string codigo = solicitado.CodigoProducto.Trim();
                DetallePedido existente = porCodigo.Obtener(codigo);
                if (existente != null)
                {
                    existente.Cantidad += solicitado.Cantidad;
                }
                else
                {
                    decimal precio = BuscarPrecio(codigo);
                    DetallePedido nuevo = new DetallePedido(codigo, solicitado.Cantidad, precio);
                    porCodigo.Insertar(codigo, nuevo);
                    resultado.Agregar(nuevo);
                }
            }
            return resultado;
        }

        // Recibe detalles ya normalizados. Si algún producto no alcanza, Completa queda en false con el motivo.
        public AsignacionProveedores Asignar(ListaDinamica<DetallePedido> detalles)
        {
            if (detalles == null)
            {
                throw new ArgumentNullException("detalles");
            }

            AsignacionProveedores asignacion = new AsignacionProveedores();
            for (int i = 0; i < detalles.Cantidad; i++)
            {
                DetallePedido detalle = detalles.Obtener(i);
                asignacion.DetallesPedido.Agregar(detalle);

                int faltante = detalle.Cantidad;

                // 1. La sede local primero: así se evitan mensajes innecesarios.
                ItemInventario local = inventarioLocal.Consultar(detalle.CodigoProducto);
                if (local != null && local.Disponible > 0)
                {
                    int tomar = Minimo(faltante, local.Disponible);
                    asignacion.AgregarDetalle(codigoSedeLocal, new DetallePedido(detalle.CodigoProducto, tomar, detalle.PrecioUnitario));
                    faltante -= tomar;
                }

                // 2. Las otras sedes, de la que tiene más unidades a la que tiene menos.
                if (faltante > 0)
                {
                    ListaDinamica<OpcionProveedor> opciones = OpcionesRemotas(detalle.CodigoProducto);
                    for (int j = 0; j < opciones.Cantidad && faltante > 0; j++)
                    {
                        OpcionProveedor opcion = opciones.Obtener(j);
                        int tomar = Minimo(faltante, opcion.Disponible);
                        asignacion.AgregarDetalle(opcion.CodigoSede, new DetallePedido(detalle.CodigoProducto, tomar, detalle.PrecioUnitario));
                        faltante -= tomar;
                    }
                }

                if (faltante > 0)
                {
                    int disponibleTotal = detalle.Cantidad - faltante;
                    asignacion.Completa = false;
                    asignacion.Motivo = "No hay unidades suficientes de " + detalle.CodigoProducto
                        + ": se pidieron " + detalle.Cantidad + " y entre todas las sedes hay " + disponibleTotal + ".";
                    return asignacion;
                }
            }

            asignacion.Completa = true;
            return asignacion;
        }

        private ListaDinamica<OpcionProveedor> OpcionesRemotas(string codigoProducto)
        {
            ListaDinamica<OpcionProveedor> opciones = new ListaDinamica<OpcionProveedor>();
            ProductoGlobal global = inventarioGlobal.Consultar(codigoProducto);
            if (global == null)
            {
                return opciones;
            }
            for (int i = 0; i < global.Existencias.Cantidad; i++)
            {
                ExistenciaSede existencia = global.Existencias.Obtener(i);
                if (existencia.CodigoSede != codigoSedeLocal && existencia.Cantidad > 0)
                {
                    opciones.Agregar(new OpcionProveedor(existencia.CodigoSede, existencia.Cantidad));
                }
            }
            MergeSort.Ordenar(opciones);
            return opciones;
        }

        private decimal BuscarPrecio(string codigo)
        {
            ItemInventario local = inventarioLocal.Consultar(codigo);
            if (local != null)
            {
                return local.Producto.Precio;
            }
            ProductoGlobal global = inventarioGlobal.Consultar(codigo);
            if (global != null)
            {
                return global.Producto.Precio;
            }
            throw new ArgumentException("El producto " + codigo + " no existe en el catálogo.", "codigo");
        }

        private int Minimo(int a, int b)
        {
            if (a < b)
            {
                return a;
            }
            return b;
        }
    }
}
