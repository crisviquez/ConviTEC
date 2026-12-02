using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    public class Estadisticas
    {
        private RegistroVentas ventas;
        private GestorPedidos pedidos;

        public Estadisticas(RegistroVentas ventas, GestorPedidos pedidos)
        {
            if (ventas == null)
            {
                throw new ArgumentNullException("ventas");
            }
            if (pedidos == null)
            {
                throw new ArgumentNullException("pedidos");
            }
            this.ventas = ventas;
            this.pedidos = pedidos;
        }

        // Producto con mayores ingresos (unidades x precio). Devuelve null si no hay ventas.
        public IngresoProducto ProductoEstrella()
        {
            ArbolAVL<IngresoProducto> acumulados = new ArbolAVL<IngresoProducto>();
            ListaDinamica<Venta> todas = ventas.ObtenerTodas();

            for (int i = 0; i < todas.Cantidad; i++)
            {
                Venta venta = todas.Obtener(i);
                IngresoProducto acumulado = acumulados.Buscar(venta.CodigoProducto);
                if (acumulado == null)
                {
                    acumulado = new IngresoProducto(venta.CodigoProducto);
                    acumulados.Insertar(venta.CodigoProducto, acumulado);
                }
                acumulado.Sumar(venta.Cantidad, venta.MontoTotal);
            }

            ListaDinamica<IngresoProducto> lista = acumulados.ObtenerValoresEnOrden();
            IngresoProducto mejor = null;
            for (int i = 0; i < lista.Cantidad; i++)
            {
                IngresoProducto actual = lista.Obtener(i);
                if (mejor == null || actual.Ingreso > mejor.Ingreso)
                {
                    mejor = actual;
                }
            }
            return mejor;
        }

        // Pedidos entregados con menor rendimiento (monto / minutos), del peor al mejor.
        public ListaDinamica<RendimientoPedido> PeoresPedidos(int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.", "cantidad");
            }

            ListaDinamica<Pedido> entregados = pedidos.ObtenerEntregados();
            ListaDinamica<RendimientoPedido> rendimientos = new ListaDinamica<RendimientoPedido>();
            for (int i = 0; i < entregados.Cantidad; i++)
            {
                rendimientos.Agregar(new RendimientoPedido(entregados.Obtener(i)));
            }

            MergeSort.Ordenar(rendimientos);

            ListaDinamica<RendimientoPedido> peores = new ListaDinamica<RendimientoPedido>();
            for (int i = 0; i < rendimientos.Cantidad && i < cantidad; i++)
            {
                peores.Agregar(rendimientos.Obtener(i));
            }
            return peores;
        }
    }
}
