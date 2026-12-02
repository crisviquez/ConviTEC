# Integración de Grafo, Dijkstra y Mensajería

## Grafo y Dijkstra

El proyecto `ConviTEC.Grado` (carpeta `src/ConviTEC.Grafo`) contiene:

- `Grafo`: grafo no dirigido ponderado implementado con matriz de adyacencia.
- `ResultadoDijkstra`: distancias, alcanzabilidad y reconstrucción de camino.
- `PlanificadorEntregas`: elige el destino pendiente más cercano, agrupa los pedidos con el mismo destino y recalcula Dijkstra después de cada parada.
- `GestorRecorridos`: salidas de las 11:00 y 15:00, entrega paso a paso y registro del tiempo total.

Cargar la red y registrar los códigos de sede como alias (la aplicación lo hace a partir de `sedes.json`):

```csharp
Grafo grafo = Grafo.CargarDesdeJson("datos_ejemplo/rutas.json");
grafo.RegistrarAlias("LIB", "Liberia (Sede)");
ResultadoDijkstra resultado = grafo.Dijkstra("LIB");
int minutos = resultado.ObtenerDistancia("Canas"); // 65
ListaDinamica<string> camino = resultado.ObtenerCamino("Canas");
bool llega = resultado.EsAlcanzable("Cartago"); // false: Guanacaste es un componente aislado
```

Los nombres se comparan sin distinguir mayúsculas ni tildes, por lo que `Canas` y `Cañas` identifican el mismo vértice.

Planificar pedidos pendientes:

```csharp
PlanificadorEntregas planificador = new PlanificadorEntregas(grafo);
ResultadoPlanEntrega plan = planificador.Planificar("LIB", sedeLocal.Pedidos.ObtenerPendientes());
// plan.Paradas: entregas alcanzables en orden de selección (con MinutosAcumulados).
// plan.PedidosInalcanzables: pedidos sin ruta.
// plan.TiempoTotal: suma de los tiempos entre paradas (no incluye el regreso a la sede).

GestorRecorridos recorridos = new GestorRecorridos(sedeLocal, grafo, "Liberia (Sede)", null);
recorridos.IniciarRecorrido(DateTime.Now);
ParadaRealizada parada = recorridos.EntregarSiguiente(DateTime.Now); // entrega y registra las ventas
```

## Mensajería

`ConviTEC.Mensajeria` usa RabbitMQ.Client 6.8.1 detrás de la interfaz `ITransporteMensajes`. También hay `TransporteHttp`, una alternativa sin broker, y `TransporteMemoria` para las pruebas. Cada sede ejecuta su propio backend y crea su transporte con su código de sede:

```csharp
ITransporteMensajes transporte = new RabbitMqMensajero("localhost", "LIB", "guest", "guest");
ProcesadorMensajes procesador = new ProcesadorMensajes(sedeLocal, inventarioGlobal, transporte);
procesador.EstablecerSedesRed(codigosDeTodasLasSedes);
CoordinadorReservasDistribuidas coordinador = new CoordinadorReservasDistribuidas(procesador);
procesador.Iniciar();
procesador.AnunciarInicio(); // envía el inventario propio y pide el de las demás
```

El flujo completo de un pedido está en `GestorPedidosDistribuidos.RealizarPedido(destino, productos)`:

1. Asigna los proveedores.
2. Reserva en la sede local.
3. Pide reservas a las demás (`coordinador.Iniciar` y luego `EsperarRespuestas`).
4. Verifica la ruta con Dijkstra.
5. Termina con `coordinador.Confirmar` o con `coordinador.Cancelar`.

Mensajes soportados:

- `SolicitarSincronizacion`: una sede que arranca pide el inventario de las demás.
- `SincronizarInventario`: actualiza la copia del inventario global llamando a `InventarioGlobal.ActualizarExistencia`.
- `SolicitarReserva`: pide a una sede proveedora reservar todos los detalles recibidos.
- `RespuestaReserva`: comunica si la reserva completa fue aceptada. Incluye los detalles para poder cancelar una aceptación tardía.
- `ConfirmarReserva`: descuenta del inventario las unidades previamente reservadas.
- `CancelarReserva`: libera las unidades reservadas.

La sede proveedora siempre ejecuta `SedeLocal.ReservarDetalles`, `ConfirmarDetalles` o `LiberarDetalles` sobre su propio inventario. Nunca se accede directamente al inventario de otra sede.

## Dependencia y ejecución

```bash
dotnet restore ConviTEC.sln
dotnet build ConviTEC.sln
```

RabbitMQ debe estar ejecutándose y todas las instancias deben apuntar al mismo servidor. Para pruebas locales se puede usar `localhost`. Para computadoras distintas, use la IP del equipo donde corre RabbitMQ y credenciales propias (no use `guest` de forma remota). Más detalles en [INSTRUCCIONES.md](INSTRUCCIONES.md).
