# 02 · ConviTEC.Modelo (persona A)

Clases que solo **guardan datos** (entidades del enunciado). Casi no tienen lógica. Diagrama: `docs/uml/img/03_modelo.png`

| Archivo | Clase(s) | Qué representa | Detalles importantes |
|---|---|---|---|
| `Producto.cs` | `Producto` | Un producto: Codigo, Nombre, Descripcion, Categoria, Precio | Implementa `IComparable` por código (para poder ordenarlo) |
| `Sede.cs` | `Sede` | Codigo, Nombre, Ubicacion (provincia) | Dos constructores (con y sin ubicación) |
| `ItemInventario.cs` | `ItemInventario` | Un producto dentro del inventario de una sede | `Cantidad` (existencias), `Reservada` y la propiedad calculada **`Disponible = Cantidad − Reservada`**. `IComparable` por código |
| `DetallePedido.cs` | `DetallePedido` | Una línea de un pedido: código, cantidad, precio unitario | `MontoTotal = Cantidad × PrecioUnitario` |
| `Pedido.cs` | `Pedido`, enum `EstadoPedido` | Un pedido completo | Id, FechaCreacion, Estado (Pendiente/Entregado/Cancelado), CodigoSedeOrigen, CodigoDestino (lugar del grafo), Detalles, **SedesParticipantes**, **TiempoTraslado** (se llena al entregar), **Motivo** (por qué se canceló). `MontoTotal` suma los detalles. `AgregarSedeParticipante` no repite sedes |
| `Venta.cs` | `Venta` | Una venta de un producto | Sede, producto, cantidad, precio, fecha, **IdPedido** (vacío si fue en mostrador). `MontoTotal` |
| `ProductoGlobal.cs` | `ProductoGlobal`, `ExistenciaSede` | Un producto del catálogo global y cuánto tiene cada sede | `ActualizarExistencia(sede, cant)` reemplaza o agrega; `ObtenerCantidad(sede)` devuelve 0 si la sede no lo reportó; `CantidadTotal` suma todas |
| `IngresoProducto.cs` | `IngresoProducto` | Acumulador para el producto estrella | `Sumar(cantidad, monto)` |
| `RendimientoPedido.cs` | `RendimientoPedido` | Rendimiento de un pedido entregado | `Rendimiento = Monto / TiempoTraslado`. Si el tiempo es 0 (entrega en la misma sede), se usa `decimal.MaxValue` (el mejor posible). `CompareTo` ordena de menor a mayor y desempata por id |
| `RecorridoEntrega.cs` | `RecorridoEntrega`, `ParadaRealizada`, enum `EstadoRecorrido` | Una salida del vehículo y sus paradas | Salida ("11:00"/"15:00"), FechaInicio/Fin, Estado (EnCurso/Finalizado), UbicacionInicial/Actual, **TiempoTotal**, Paradas. Cada `ParadaRealizada` tiene destino, minutos del tramo, minutos acumulados, camino e ids de los pedidos entregados |

**Por qué `CodigoDestino` es un nombre de lugar y no una sede:** el pedido se entrega en cualquier vértice del grafo (Cañas, Heredia…), no solo en sedes.
