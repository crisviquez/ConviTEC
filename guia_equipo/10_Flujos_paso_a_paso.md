# 10 · Qué pasa, archivo por archivo, en cada operación

## A. Arranca una sede (`dotnet run ... --Sede LIB`)

1. `Program.Main` → `OpcionesSede.Leer`.
2. `ContextoSede.Crear`:
   1. `ConfiguracionRed.CargarSedes("sedes.json")` y busca LIB.
   2. `SemillaDatos.SembrarInventario`: si `data/LIB/inventario.json` no existe, lo copia de `datos_ejemplo/LIB`.
   3. `AlmacenSede.CargarSede`: JSON → AVL, listas y tabla hash. `AlmacenGlobal.Cargar` hace lo mismo con el catálogo global.
   4. `Grafo.CargarDesdeJson("rutas.json")` + `RegistrarAlias` de las 4 sedes.
   5. `AlmacenRecorridos.Cargar` → `GestorRecorridos`.
   6. `RabbitMqMensajero` conecta (o queda "sin conexión") → `ProcesadorMensajes` → `CoordinadorReservasDistribuidas` → `Procesador.Iniciar()` (empieza a consumir la cola `sede.LIB`).
   7. `GestorPedidosDistribuidos`.
3. El servidor web empieza a escuchar en el puerto 5001.
4. `AlIniciar` → `Procesador.AnunciarInicio()`: envía `SincronizarInventario` de cada producto a ALA, SJO y LIM, y les envía `SolicitarSincronizacion`. Cada una responde con su inventario, y así se llena el **catálogo global** de LIB.

## B. Pedido en Liberia: 6 leches + 25 cafés, destino Cañas

1. `app.js realizarPedido` → POST `/api/pedidos` → `PedidosController.Realizar` → `GestorPedidosDistribuidos.RealizarPedido("Cañas", ...)`.
2. Valida el destino (`Grafo.ContieneVertice`) → `AsignadorProveedores.NormalizarSolicitud` (precios) → crea el `Pedido LIB-0001`.
3. `Asignar`: el café sale 20 de LIB y 5 de SJO; la leche (LIB no tiene), 6 de SJO, que es la que más tiene según el catálogo global.
4. `SedeLocal.ReservarDetalles` reserva los 20 cafés de LIB.
5. `Coordinador.Iniciar` → `ProcesadorMensajes.SolicitarReserva` → **RabbitMQ** → cola `sede.SJO`.
6. **En SJO:** `ProcesadorMensajes.Procesar` → `ReservarDetalles` (5 cafés + 6 leches) → publica `RespuestaReserva(aceptada)` a `sede.LIB` → sincroniza lo disponible con las demás.
7. **En LIB:** `Procesar(RespuestaReserva)` → evento → `Coordinador.AlRecibirRespuesta` → todas respondieron → despierta a `EsperarRespuestas`.
8. `Grafo.Dijkstra("Liberia (Sede)").EsAlcanzable("Cañas")` → sí (65 min).
9. `SedeLocal.AceptarPedido` confirma los 20 cafés (`Cantidad` baja) y el pedido queda **Pendiente**.
10. `Coordinador.Confirmar` → `ConfirmarReserva` → en SJO, `ConfirmarDetalles` (baja su inventario) + sincroniza.
11. `ContextoSede.Guardar` → JSON. La API responde "Pedido LIB-0001 aceptado… Sedes participantes: SJO, LIB" (en el orden en que se asignaron: primero la leche, luego el café).

**Si el destino fuera Cartago:** en el paso 8 no es alcanzable → `RegistrarPedidoCancelado` (libera los 20 cafés de LIB) → `Coordinador.Cancelar` → en SJO, `LiberarDetalles`. El pedido queda Cancelado con el motivo "No existe una ruta…".

**Si SJO estuviera apagada:**
- Con RabbitMQ: la solicitud queda en la cola, se agota el tiempo (8 s) y el pedido se cancela. Cuando SJO vuelva, reservará y responderá; LIB verá que esa respuesta es tardía y le enviará `CancelarReserva`. Al final no queda nada reservado.
- Con HTTP: el envío falla de inmediato y el pedido se cancela.

## C. Recorrido de entrega en San José

1. **Iniciar salida:** `EntregasController.Iniciar` → `GestorRecorridos.IniciarRecorrido` crea `SJO-R001` (salida 11:00 o 15:00).
2. **Entregar:** `EntregarSiguiente` → `PlanificadorEntregas.CalcularSiguienteParada("San José (Sede)", pendientes)` → `Dijkstra` → elige Heredia (20).
3. Para cada pedido a Heredia: `SedeLocal.EntregarPedido(id, 20)` → `GestorPedidos.MarcarEntregado` + `RegistroVentas.RegistrarPedidoEntregado` (crea las ventas).
4. El vehículo queda en Heredia. Al volver a entregar, `Dijkstra("Heredia")` → Cartago (65) → entrega los 2 pedidos con tiempo acumulado 85.
5. Cuando ya no queda nada alcanzable, el recorrido se **finaliza** y el `TiempoTotal` queda guardado en `recorridos.json`.
6. Ahora **Estadísticas** muestra el producto estrella y los peores pedidos (monto ÷ minutos acumulados).

## D. Incorporar unidades en Limón

`InventarioController.AgregarUnidades` → `InventarioLocal.AgregarUnidades` (busca en el AVL y suma) → `ContextoSede.AvisarCambioInventario` → `ProcesadorMensajes.SincronizarProductos` → mensajes `SincronizarInventario` a LIB, ALA y SJO → cada una actualiza su `InventarioGlobal` → `Guardar`.

## E. Se cierra y se vuelve a abrir una sede

Cada operación ya guardó los JSON (`ArchivoJson.Escribir` con `.tmp` y luego mover). Al arrancar de nuevo se repite el flujo A: los JSON se convierten en AVL, listas y tabla hash; los pedidos pendientes vuelven a la lista de pendientes por su estado, y un recorrido "EnCurso" continúa donde iba.
