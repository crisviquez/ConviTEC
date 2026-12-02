# 07 · ConviTEC.Web: arranque y API REST (persona C)

Diagrama: `docs/uml/img/09_web.png`

---

## Program.cs: el punto de entrada

1. Crea el `WebApplicationBuilder` (lee `appsettings.json` y los argumentos de la línea de comandos).
2. `OpcionesSede.Leer` toma la sede, el transporte, RabbitMQ y las rutas de los archivos.
3. `ContextoSede.Crear(opciones)` arma toda la sede. Si falla (por ejemplo, la sede no está en `sedes.json`), muestra el error y termina.
4. Si no se pasó `--urls`, escucha en el puerto de la sede según `sedes.json` (`DireccionEscucha`, en todas las interfaces de red: `0.0.0.0`).
5. Registra el contexto como **singleton** (una sola instancia que comparten todos los controladores), los controladores y los archivos estáticos (`wwwroot`).
6. `ApplicationStarted` → `contexto.AlIniciar()`, que anuncia el inicio a las otras sedes. Se hace aquí porque el servidor ya escucha y puede recibir las respuestas.
7. `ApplicationStopping` → `contexto.AlCerrar()`, que guarda y cierra la mensajería.

## Servicios/OpcionesSede.cs

Lee cada clave con un valor por defecto. Convierte las rutas relativas (`../../data`) en absolutas a partir de la carpeta del proyecto web.

## Servicios/ContextoSede.cs: arma una sede completa

`Crear(opciones)`, en orden:
1. `ConfiguracionRed.CargarSedes` y busca la sede de esta instancia.
2. `SemillaDatos.SembrarInventario` (solo si es la primera vez).
3. Carga la sede (`AlmacenSede.CargarSede`), el inventario global y actualiza en la copia global lo propio.
4. Carga el grafo y **registra los alias** de todas las sedes. Verifica que el vértice de esta sede exista.
5. Crea el `GestorRecorridos` con los recorridos guardados.
6. `CrearTransporte`:
   - `RabbitMQ`: intenta conectar; si falla, la sede sigue sin mensajería y `EstadoMensajeria` lo explica.
   - `Http`: arma una tabla hash con la URL de cada sede.
   - `Ninguno`: no crea transporte.
7. Si hay transporte: `ProcesadorMensajes` (con la lista de sedes), `CoordinadorReservasDistribuidas` y `Procesador.Iniciar()`.
8. Crea el `GestorPedidosDistribuidos` y conecta los eventos `EstadoCambiado` a `Guardar()`.

Otros métodos:
- `Guardar()`: dentro de `lock (Sede)`, guarda los 5 archivos JSON.
- `AvisarCambioInventario(codigos)`: después de agregar unidades, una venta o un producto nuevo; sincroniza con las demás sedes y guarda.
- `MensajeriaConectada`: lo usa el encabezado de la página.

## Dtos/

- `SolicitudesApi.cs`: lo que envía el navegador (`PedidoSolicitud`, `UnidadesSolicitud`, `ProductoNuevoSolicitud`).
- `RespuestasApi.cs`: lo que devuelve la API (todas usan **arreglos**).
- `Convertidor.cs`: convierte las estructuras propias a respuestas. Por ejemplo, `Pedido(...)` agrega el nombre de cada producto, buscado en el catálogo global, y el estado en texto. `Rendimiento(...)` marca "Sin traslado" cuando el tiempo es 0.

## Controllers/

Todos heredan de `ControladorBase`, que da acceso a `Contexto` y a `Error(mensaje)` (un 400 con `{mensaje}` y sin el "(Parameter 'x')" que agrega .NET). Las lecturas se hacen dentro de `lock (Contexto.Sede)`, para que el hilo de mensajes no cambie los datos a mitad de la respuesta.

| Controlador | Rutas | Qué llama |
|---|---|---|
| `SedeController` | GET `/api/sede` | Datos de la configuración, estado de la mensajería, `ProximaSalida`, lista de sedes |
| `InventarioController` | GET `/api/inventario`, GET `/{codigo}`, POST `unidades` / `productos` / `ventas` | `InventarioLocal` y `SedeLocal.VenderDirecto`, luego `AvisarCambioInventario` |
| `CatalogoController` | GET `/api/catalogo` | `InventarioGlobal.ListarCatalogo` |
| `PedidosController` | GET `/api/pedidos`, GET `pendientes`, POST | POST → `GestorPedidosDistribuidos.RealizarPedido`; siempre 200 con aceptado y mensaje |
| `VentasController` | GET `/api/ventas` | `RegistroVentas` y `TotalIngresos` |
| `EstadisticasController` | GET `estrella`, GET `peores?cantidad=` | `Estadisticas` |
| `RutasController` | GET `grafo`, `destinos`, `camino` | `Grafo.ObtenerVertices` / `ObtenerAristas` / `Dijkstra` |
| `EntregasController` | GET estado, `plan`, `recorridos`; POST `iniciar` / `entregar` / `finalizar` | `GestorRecorridos` y luego `Guardar()` |
| `MensajesController` | POST `/api/mensajes` | `TransporteHttp.Recibir` (solo en modo HTTP) |

## appsettings.json

Valores por defecto: sede SJO, transporte RabbitMQ, credenciales `guest`, carpetas de datos, `TiempoEsperaMs` = 8000 y logs mínimos.
