using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;

namespace ConviTEC.Persistencia
{
    // Guarda y carga los datos de UNA sede en su propia carpeta (por ejemplo data/LIB/).
    // Archivos: inventario.json, pedidos.json y ventas.json.
    public class AlmacenSede
    {
        private string carpeta;

        public AlmacenSede(string carpeta)
        {
            if (carpeta == null || carpeta.Length == 0)
            {
                throw new ArgumentException("La carpeta no puede estar vacía.", "carpeta");
            }
            this.carpeta = carpeta;
        }

        public string RutaInventario
        {
            get { return Path.Combine(carpeta, "inventario.json"); }
        }

        public string RutaPedidos
        {
            get { return Path.Combine(carpeta, "pedidos.json"); }
        }

        public string RutaVentas
        {
            get { return Path.Combine(carpeta, "ventas.json"); }
        }

        public void GuardarTodo(SedeLocal sede)
        {
            GuardarInventario(sede.Inventario);
            GuardarPedidos(sede.Pedidos);
            GuardarVentas(sede.Ventas);
        }

        // Si no hay archivos, devuelve una sede vacía.
        public SedeLocal CargarSede(Sede sede)
        {
            InventarioLocal inventario = CargarInventario();
            GestorPedidos pedidos = CargarPedidos();
            RegistroVentas ventas = CargarVentas();
            return new SedeLocal(sede, inventario, pedidos, ventas);
        }

        // ---------- Inventario ----------

        public void GuardarInventario(InventarioLocal inventario)
        {
            ListaDinamica<ItemInventario> items = inventario.ListarOrdenado();
            List<ItemInventarioDto> dtos = new List<ItemInventarioDto>();

            for (int i = 0; i < items.Cantidad; i++)
            {
                ItemInventario item = items.Obtener(i);
                ItemInventarioDto dto = new ItemInventarioDto();
                dto.Codigo = item.Producto.Codigo;
                dto.Nombre = item.Producto.Nombre;
                dto.Descripcion = item.Producto.Descripcion;
                dto.Categoria = item.Producto.Categoria;
                dto.Precio = item.Producto.Precio;
                dto.Cantidad = item.Cantidad;
                dto.Reservada = item.Reservada;
                dtos.Add(dto);
            }

            ArchivoJson.Escribir(RutaInventario, Serializar(dtos));
        }

        public InventarioLocal CargarInventario()
        {
            InventarioLocal inventario = new InventarioLocal();
            string json = ArchivoJson.Leer(RutaInventario);
            if (EstaVacio(json) == true)
            {
                return inventario;
            }

            List<ItemInventarioDto> dtos = Deserializar<ItemInventarioDto>(json, RutaInventario);
            for (int i = 0; i < dtos.Count; i++)
            {
                ItemInventarioDto dto = dtos[i];

                if (dto == null || dto.Codigo == null || dto.Codigo.Length == 0)
                {
                    throw new InvalidDataException("Hay un producto sin código en: " + RutaInventario);
                }
                if (dto.Cantidad < 0 || dto.Reservada < 0 || dto.Reservada > dto.Cantidad || dto.Precio < 0)
                {
                    throw new InvalidDataException("Datos inválidos para el producto " + dto.Codigo + " en: " + RutaInventario);
                }
                if (inventario.Consultar(dto.Codigo) != null)
                {
                    throw new InvalidDataException("Producto duplicado " + dto.Codigo + " en: " + RutaInventario);
                }

                Producto producto = new Producto(dto.Codigo, dto.Nombre, dto.Descripcion, dto.Categoria, dto.Precio);
                inventario.RegistrarProducto(producto, dto.Cantidad);
                inventario.Consultar(dto.Codigo).Reservada = dto.Reservada;
            }
            return inventario;
        }

        // ---------- Pedidos (el historial completo; los pendientes se deducen del estado) ----------

        public void GuardarPedidos(GestorPedidos gestor)
        {
            ListaDinamica<Pedido> historial = gestor.ObtenerHistorial();
            List<PedidoDto> dtos = new List<PedidoDto>();

            for (int i = 0; i < historial.Cantidad; i++)
            {
                Pedido pedido = historial.Obtener(i);
                PedidoDto dto = new PedidoDto();
                dto.Id = pedido.Id;
                dto.FechaCreacion = pedido.FechaCreacion;
                dto.Estado = EstadoATexto(pedido.Estado);
                dto.CodigoSedeOrigen = pedido.CodigoSedeOrigen;
                dto.CodigoDestino = pedido.CodigoDestino;
                dto.TiempoTraslado = pedido.TiempoTraslado;
                dto.Motivo = pedido.Motivo;

                for (int j = 0; j < pedido.SedesParticipantes.Cantidad; j++)
                {
                    dto.SedesParticipantes.Add(pedido.SedesParticipantes.Obtener(j));
                }

                for (int j = 0; j < pedido.Detalles.Cantidad; j++)
                {
                    DetallePedido detalle = pedido.Detalles.Obtener(j);
                    DetallePedidoDto detalleDto = new DetallePedidoDto();
                    detalleDto.CodigoProducto = detalle.CodigoProducto;
                    detalleDto.Cantidad = detalle.Cantidad;
                    detalleDto.PrecioUnitario = detalle.PrecioUnitario;
                    dto.Detalles.Add(detalleDto);
                }

                dtos.Add(dto);
            }

            ArchivoJson.Escribir(RutaPedidos, Serializar(dtos));
        }

        public GestorPedidos CargarPedidos()
        {
            GestorPedidos gestor = new GestorPedidos();
            string json = ArchivoJson.Leer(RutaPedidos);
            if (EstaVacio(json) == true)
            {
                return gestor;
            }

            List<PedidoDto> dtos = Deserializar<PedidoDto>(json, RutaPedidos);
            for (int i = 0; i < dtos.Count; i++)
            {
                PedidoDto dto = dtos[i];
                if (dto == null)
                {
                    throw new InvalidDataException("Hay un pedido vacío en: " + RutaPedidos);
                }

                try
                {
                    gestor.Agregar(ConvertirPedido(dto));
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidDataException("Pedido inválido en: " + RutaPedidos, ex);
                }
                catch (InvalidOperationException ex)
                {
                    throw new InvalidDataException("Pedido repetido en: " + RutaPedidos, ex);
                }
            }
            return gestor;
        }

        private Pedido ConvertirPedido(PedidoDto dto)
        {
            Pedido pedido = new Pedido(dto.Id, dto.CodigoSedeOrigen, dto.CodigoDestino);
            pedido.FechaCreacion = dto.FechaCreacion;
            pedido.Estado = TextoAEstado(dto.Estado);
            pedido.TiempoTraslado = dto.TiempoTraslado;
            if (dto.Motivo != null)
            {
                pedido.Motivo = dto.Motivo;
            }

            if (dto.SedesParticipantes != null)
            {
                for (int j = 0; j < dto.SedesParticipantes.Count; j++)
                {
                    pedido.AgregarSedeParticipante(dto.SedesParticipantes[j]);
                }
            }

            if (dto.Detalles != null)
            {
                for (int j = 0; j < dto.Detalles.Count; j++)
                {
                    DetallePedidoDto d = dto.Detalles[j];
                    if (d == null)
                    {
                        throw new InvalidDataException("Hay un detalle vacío en el pedido " + dto.Id);
                    }
                    pedido.Detalles.Agregar(new DetallePedido(d.CodigoProducto, d.Cantidad, d.PrecioUnitario));
                }
            }
            return pedido;
        }

        // ---------- Ventas ----------

        public void GuardarVentas(RegistroVentas registro)
        {
            ListaDinamica<Venta> ventas = registro.ObtenerTodas();
            List<VentaDto> dtos = new List<VentaDto>();

            for (int i = 0; i < ventas.Cantidad; i++)
            {
                Venta venta = ventas.Obtener(i);
                VentaDto dto = new VentaDto();
                dto.CodigoSede = venta.CodigoSede;
                dto.CodigoProducto = venta.CodigoProducto;
                dto.Cantidad = venta.Cantidad;
                dto.PrecioUnitario = venta.PrecioUnitario;
                dto.FechaVenta = venta.FechaVenta;
                dto.IdPedido = venta.IdPedido;
                dtos.Add(dto);
            }

            ArchivoJson.Escribir(RutaVentas, Serializar(dtos));
        }

        public RegistroVentas CargarVentas()
        {
            RegistroVentas registro = new RegistroVentas();
            string json = ArchivoJson.Leer(RutaVentas);
            if (EstaVacio(json) == true)
            {
                return registro;
            }

            List<VentaDto> dtos = Deserializar<VentaDto>(json, RutaVentas);
            for (int i = 0; i < dtos.Count; i++)
            {
                VentaDto dto = dtos[i];
                if (dto == null)
                {
                    throw new InvalidDataException("Hay una venta vacía en: " + RutaVentas);
                }
                try
                {
                    Venta venta = new Venta(dto.CodigoSede, dto.CodigoProducto, dto.Cantidad, dto.PrecioUnitario, dto.FechaVenta);
                    if (dto.IdPedido != null)
                    {
                        venta.IdPedido = dto.IdPedido;
                    }
                    registro.Registrar(venta);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidDataException("Venta inválida en: " + RutaVentas, ex);
                }
            }
            return registro;
        }

        // ---------- Auxiliares ----------

        private bool EstaVacio(string json)
        {
            return json == null || json.Trim().Length == 0;
        }

        private string Serializar<T>(List<T> datos)
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;
            return JsonSerializer.Serialize(datos, opciones);
        }

        private List<T> Deserializar<T>(string json, string ruta)
        {
            List<T> resultado = null;
            try
            {
                resultado = JsonSerializer.Deserialize<List<T>>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("El archivo está dañado: " + ruta, ex);
            }

            if (resultado == null)
            {
                throw new InvalidDataException("El archivo no tiene datos válidos: " + ruta);
            }
            return resultado;
        }

        private string EstadoATexto(EstadoPedido estado)
        {
            if (estado == EstadoPedido.Pendiente)
            {
                return "Pendiente";
            }
            if (estado == EstadoPedido.Entregado)
            {
                return "Entregado";
            }
            return "Cancelado";
        }

        private EstadoPedido TextoAEstado(string texto)
        {
            if (texto == "Pendiente")
            {
                return EstadoPedido.Pendiente;
            }
            if (texto == "Entregado")
            {
                return EstadoPedido.Entregado;
            }
            if (texto == "Cancelado")
            {
                return EstadoPedido.Cancelado;
            }
            throw new InvalidDataException("Estado de pedido desconocido: " + texto);
        }
    }
}
