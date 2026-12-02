using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Logica;
using ConviTEC.Modelo;

namespace ConviTEC.Web.Dtos
{
    // Pasa de las estructuras propias a los DTO de respuesta (arreglos) que entiende el serializador JSON.
    // Debe llamarse dentro de lock (Sede) para leer un estado consistente.
    public static class Convertidor
    {
        public static ItemInventarioRespuesta Item(ItemInventario item)
        {
            ItemInventarioRespuesta dto = new ItemInventarioRespuesta();
            dto.Codigo = item.Producto.Codigo;
            dto.Nombre = item.Producto.Nombre;
            dto.Descripcion = item.Producto.Descripcion;
            dto.Categoria = item.Producto.Categoria;
            dto.Precio = item.Producto.Precio;
            dto.Cantidad = item.Cantidad;
            dto.Reservada = item.Reservada;
            dto.Disponible = item.Disponible;
            return dto;
        }

        public static ProductoGlobalRespuesta ProductoGlobal(ProductoGlobal global)
        {
            ProductoGlobalRespuesta dto = new ProductoGlobalRespuesta();
            dto.Codigo = global.Producto.Codigo;
            dto.Nombre = global.Producto.Nombre;
            dto.Descripcion = global.Producto.Descripcion;
            dto.Categoria = global.Producto.Categoria;
            dto.Precio = global.Producto.Precio;
            dto.Total = global.CantidadTotal;
            dto.Existencias = new ExistenciaRespuesta[global.Existencias.Cantidad];
            for (int i = 0; i < global.Existencias.Cantidad; i++)
            {
                ExistenciaRespuesta existencia = new ExistenciaRespuesta();
                existencia.CodigoSede = global.Existencias.Obtener(i).CodigoSede;
                existencia.Cantidad = global.Existencias.Obtener(i).Cantidad;
                dto.Existencias[i] = existencia;
            }
            return dto;
        }

        public static PedidoRespuesta Pedido(Pedido pedido, InventarioGlobal global)
        {
            PedidoRespuesta dto = new PedidoRespuesta();
            dto.Id = pedido.Id;
            dto.Fecha = pedido.FechaCreacion;
            dto.Estado = EstadoTexto(pedido.Estado);
            dto.Destino = pedido.CodigoDestino;
            dto.MontoTotal = pedido.MontoTotal;
            dto.TiempoTraslado = pedido.TiempoTraslado;
            dto.Motivo = pedido.Motivo;
            dto.SedesParticipantes = Textos(pedido.SedesParticipantes);
            dto.Detalles = new DetalleRespuesta[pedido.Detalles.Cantidad];
            for (int i = 0; i < pedido.Detalles.Cantidad; i++)
            {
                DetallePedido detalle = pedido.Detalles.Obtener(i);
                DetalleRespuesta detalleDto = new DetalleRespuesta();
                detalleDto.CodigoProducto = detalle.CodigoProducto;
                detalleDto.Nombre = NombreProducto(global, detalle.CodigoProducto);
                detalleDto.Cantidad = detalle.Cantidad;
                detalleDto.PrecioUnitario = detalle.PrecioUnitario;
                detalleDto.Monto = detalle.MontoTotal;
                dto.Detalles[i] = detalleDto;
            }
            return dto;
        }

        public static PedidoRespuesta[] Pedidos(ListaDinamica<Pedido> pedidos, InventarioGlobal global)
        {
            PedidoRespuesta[] resultado = new PedidoRespuesta[pedidos.Cantidad];
            for (int i = 0; i < pedidos.Cantidad; i++)
            {
                resultado[i] = Pedido(pedidos.Obtener(i), global);
            }
            return resultado;
        }

        public static VentaRespuesta Venta(Venta venta, InventarioGlobal global)
        {
            VentaRespuesta dto = new VentaRespuesta();
            dto.Fecha = venta.FechaVenta;
            dto.IdPedido = venta.IdPedido;
            dto.CodigoProducto = venta.CodigoProducto;
            dto.Nombre = NombreProducto(global, venta.CodigoProducto);
            dto.Cantidad = venta.Cantidad;
            dto.PrecioUnitario = venta.PrecioUnitario;
            dto.MontoTotal = venta.MontoTotal;
            return dto;
        }

        public static RendimientoRespuesta Rendimiento(RendimientoPedido rendimiento)
        {
            RendimientoRespuesta dto = new RendimientoRespuesta();
            dto.IdPedido = rendimiento.Pedido.Id;
            dto.Destino = rendimiento.Pedido.CodigoDestino;
            dto.Monto = rendimiento.Monto;
            dto.TiempoTraslado = rendimiento.TiempoTraslado;
            if (rendimiento.TiempoTraslado <= 0)
            {
                dto.SinTraslado = true;
                dto.Rendimiento = 0;
            }
            else
            {
                dto.SinTraslado = false;
                dto.Rendimiento = decimal.Round(rendimiento.Rendimiento, 2);
            }
            return dto;
        }

        public static ParadaRespuesta Parada(ParadaEntrega parada, InventarioGlobal global)
        {
            if (parada == null)
            {
                return null;
            }
            ParadaRespuesta dto = new ParadaRespuesta();
            dto.Destino = parada.Destino;
            dto.Minutos = parada.MinutosDesdeUbicacionAnterior;
            dto.MinutosAcumulados = parada.MinutosAcumulados;
            dto.Camino = Textos(parada.Camino);
            dto.Pedidos = Pedidos(parada.Pedidos, global);
            return dto;
        }

        public static PlanRespuesta Plan(string origen, ResultadoPlanEntrega plan, InventarioGlobal global)
        {
            PlanRespuesta dto = new PlanRespuesta();
            dto.Origen = origen;
            dto.TiempoTotal = plan.TiempoTotal;
            dto.Paradas = new ParadaRespuesta[plan.Paradas.Cantidad];
            for (int i = 0; i < plan.Paradas.Cantidad; i++)
            {
                dto.Paradas[i] = Parada(plan.Paradas.Obtener(i), global);
            }
            dto.Inalcanzables = Pedidos(plan.PedidosInalcanzables, global);
            return dto;
        }

        public static ParadaRealizadaRespuesta ParadaRealizada(ParadaRealizada parada)
        {
            if (parada == null)
            {
                return null;
            }
            ParadaRealizadaRespuesta dto = new ParadaRealizadaRespuesta();
            dto.Destino = parada.Destino;
            dto.Minutos = parada.Minutos;
            dto.MinutosAcumulados = parada.MinutosAcumulados;
            dto.Fecha = parada.Fecha;
            dto.Camino = Textos(parada.Camino);
            dto.IdsPedidos = Textos(parada.IdsPedidos);
            return dto;
        }

        public static RecorridoRespuesta Recorrido(RecorridoEntrega recorrido)
        {
            if (recorrido == null)
            {
                return null;
            }
            RecorridoRespuesta dto = new RecorridoRespuesta();
            dto.Id = recorrido.Id;
            dto.Salida = recorrido.Salida;
            dto.FechaInicio = recorrido.FechaInicio;
            dto.FechaFin = recorrido.FechaFin;
            if (recorrido.Estado == EstadoRecorrido.EnCurso)
            {
                dto.Estado = "En curso";
            }
            else
            {
                dto.Estado = "Finalizado";
            }
            dto.UbicacionInicial = recorrido.UbicacionInicial;
            dto.UbicacionActual = recorrido.UbicacionActual;
            dto.TiempoTotal = recorrido.TiempoTotal;
            dto.PedidosEntregados = recorrido.CantidadPedidosEntregados;
            dto.Paradas = new ParadaRealizadaRespuesta[recorrido.Paradas.Cantidad];
            for (int i = 0; i < recorrido.Paradas.Cantidad; i++)
            {
                dto.Paradas[i] = ParadaRealizada(recorrido.Paradas.Obtener(i));
            }
            return dto;
        }

        public static string[] Textos(ListaDinamica<string> lista)
        {
            string[] resultado = new string[lista.Cantidad];
            for (int i = 0; i < lista.Cantidad; i++)
            {
                resultado[i] = lista.Obtener(i);
            }
            return resultado;
        }

        public static string NombreProducto(InventarioGlobal global, string codigo)
        {
            if (codigo == null || codigo.Length == 0)
            {
                return "";
            }
            ProductoGlobal producto = global.Consultar(codigo);
            if (producto == null)
            {
                return codigo;
            }
            return producto.Producto.Nombre;
        }

        public static string EstadoTexto(EstadoPedido estado)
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
    }
}
