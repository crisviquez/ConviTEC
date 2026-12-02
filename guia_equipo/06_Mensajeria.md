# 06 · ConviTEC.Mensajeria (persona B)

Cómo se comunican las sedes y cómo se registra un pedido entre varias sedes. Diagramas: `06_mensajeria.png`, `07_mensajes.png` y `10_secuencia_pedido.png`

---

## Mensajes.cs

- `TiposMensaje`: constantes con el nombre de cada tipo de mensaje.
- `Mensaje`: el **sobre** que viaja. Tiene `Tipo`, `CodigoSedeEmisor` y `Contenido` (el JSON del mensaje concreto).
- Un DTO por tipo de mensaje: `SolicitudReservaMensaje`, `RespuestaReservaMensaje`, `ConfirmarReservaMensaje`, `CancelarReservaMensaje`, `SincronizarInventarioMensaje`, `SolicitarSincronizacionMensaje`. Usan **arreglos** (`DetalleMensaje[]`), no listas nativas.
- `ConversorDetalles`: `A_Mensajes` (ListaDinamica → arreglo) y `A_Detalles` (arreglo → ListaDinamica).

## ITransporteMensajes.cs (interfaz)

Lo único que la lógica necesita del medio:
- `Publicar<T>(tipo, contenido, sedeDestino)`
- `IniciarConsumidor(alRecibir)`
- `CodigoSede`, `Descripcion` y `EstaConectado`

Hay tres implementaciones intercambiables.

### RabbitMqMensajero.cs (la principal)

- **Constructor:** crea la conexión al broker (host, usuario y contraseña).
- **`Publicar`:**
  - Declara el exchange directo `convitec.sedes` y la cola **durable** de la sede destino (`sede.SJO`), para que el mensaje no se pierda aunque esa sede no haya arrancado.
  - Publica el mensaje como persistente con la clave de esa sede.
- **`IniciarConsumidor`:**
  - Declara y enlaza la cola propia.
  - `BasicQos(1)` hace que se atienda **un mensaje a la vez**.
  - Por cada mensaje llama a `AlLlegarMensaje`, que deserializa, procesa y confirma (`BasicAck`).
  - Si hay error, rechaza el mensaje sin reencolarlo (`BasicNack` con requeue = false), para que un mensaje dañado no se repita para siempre.

### TransporteHttp.cs (alternativa sin broker)

- **`Publicar`:**
  - Hace un POST a `<url de la sede>/api/mensajes`, con la URL tomada de `sedes.json`.
  - Si la sede no responde, se anota en `sedesCaidas` y durante 15 s se falla de inmediato (`SedeNoDisponibleException`), porque en Windows conectar a un puerto cerrado tarda unos 2 s.
- **`Recibir(mensaje)`:** lo llama el `MensajesController`; mete el mensaje en una **`Cola` propia** y despierta al hilo trabajador (`Monitor.Pulse`).
- **`ProcesarCola()`:** hilo que espera mensajes (`Monitor.Wait`) y los procesa **de uno en uno, en orden**.

### TransporteMemoria.cs (pruebas)

- `BusMemoria` conecta varias sedes dentro de un mismo proceso. Los mensajes se serializan a JSON igual que por la red.
- `Apagar()` simula una sede caída: sus mensajes se pierden.

## ProcesadorMensajes.cs

**Traduce mensajes en operaciones sobre la sede local**, siempre dentro de `lock (sedeLocal)`.

**Enviar:**
- `SolicitarReserva`, `ConfirmarReserva` y `CancelarReserva`: arman el DTO y publican.
- `AnunciarInicio()`: al arrancar, envía el inventario completo a todas las sedes y les pide el suyo.
- `SincronizarProductos(codigos)`: actualiza la copia global propia y envía la disponibilidad nueva a **todas las demás sedes** (la lista sale de `sedes.json`).

**Recibir (`Procesar(mensaje)`, un `if/else` por tipo):**
- `SincronizarInventario` → `inventarioGlobal.ActualizarExistencia` (ignora los mensajes sobre la propia sede).
- `SolicitarSincronizacion` → responde con `PublicarInventarioCompleto(quienPidio)`.
- `SolicitarReserva` → `sedeLocal.ReservarDetalles` (todo o nada). **Primero** responde `RespuestaReserva` (quien pidió está esperando) y **después** sincroniza con las demás.
- `RespuestaReserva` → dispara el evento `RespuestaReservaRecibida`, que escucha el coordinador.
- `ConfirmarReserva` → `ConfirmarDetalles` + sincronizar.
- `CancelarReserva` → `LiberarDetalles` + sincronizar.

Después de cada cambio dispara `EstadoCambiado`, que hace que la web guarde los archivos.

## CoordinadorReservasDistribuidas.cs (dos fases)

| Método | Qué hace |
|---|---|
| `Iniciar(idPedido, solicitudes)` | Guarda un `EstadoReservaDistribuida` en una tabla hash y envía `SolicitarReserva` a cada sede. Si no se puede ni enviar, cuenta como rechazo |
| `AlRecibirRespuesta(r)` | Anota la sede como aceptada o rechazada (ignora duplicados). Cuando respondieron todas, despierta a quien espera (`ManualResetEventSlim.Set`). **Si la respuesta llega tarde** (pedido ya cancelado o desconocido) y era una aceptación, envía `CancelarReserva` a esa sede |
| `EsperarRespuestas(id, ms)` | Espera hasta que respondan todas o se acabe el tiempo y devuelve `TodasAceptadas`, `TiempoAgotado` y `Motivo` |
| `Confirmar(id)` | Envía `ConfirmarReserva` a las sedes que aceptaron |
| `Cancelar(id, motivo)` | Envía `CancelarReserva` **solo a las que aceptaron**; nunca a las que no reservaron, porque se liberarían unidades de otros pedidos |

## GestorPedidosDistribuidos.cs

**`RealizarPedido(destino, productos)`**, el flujo completo (se ejecuta un pedido a la vez por sede):
1. Valida que el destino exista en el grafo y que la sede tenga un vértice válido.
2. `NormalizarSolicitud` une los repetidos, valida y pone precios. Crea el `Pedido` con su id.
3. `Asignar`. Si no alcanza en toda la red, el pedido se registra **Cancelado** con su motivo y no se reserva nada.
4. Reserva la parte local. Si falla, cancela.
5. Si hay partes de otras sedes: `coordinador.Iniciar` + `EsperarRespuestas`. Sin mensajería, cancela con la explicación correspondiente.
6. **Verifica la ruta:** `grafo.Dijkstra(sede).EsAlcanzable(destino)`.
7. Si algo falló: `RegistrarPedidoCancelado` (libera lo local) + `coordinador.Cancelar` + sincronizar. Devuelve "Pedido cancelado… Se liberaron las reservas".
8. Si todo salió bien: `AceptarPedido` (confirma lo local, el pedido queda Pendiente) + `coordinador.Confirmar` + sincronizar. Devuelve "Pedido X aceptado… Sedes participantes…".
