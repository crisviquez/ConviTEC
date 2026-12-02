# 09 · Pruebas (`tests/ConviTEC.Tests`)

164 pruebas con xUnit. Siguiendo las reglas del curso, no usan lambdas: para comprobar que algo lanza un error, se usa `try/catch` con una variable `bool lanzo`.

Correr todas: `dotnet test tests/ConviTEC.Tests`. Correr una clase: `--filter "FullyQualifiedName~GrafoTests"`.

| Archivo | Pruebas | Qué demuestra |
|---|---|---|
| `EstructurasTests` | 7 | Uso normal de lista, pila, cola, tabla hash, AVL y MergeSort |
| `EstructurasCasosTests` | 13 | Casos especiales: vacíos, claves repetidas, índices fuera de rango, balanceo del AVL |
| `ListaDinamicaCasosTests` | 4 | Eliminar (y eliminar en lista vacía), buscar existentes, inexistentes y duplicados, índices inválidos |
| `InventarioLocalTests` | 8 | Reservar, liberar, confirmar, descontar, producto inexistente, cantidades inválidas |
| `InventarioGlobalTests` | 8 | Existencias por sede, catálogo ordenado, sedes con disponibilidad |
| `GestorPedidosTests` | 8 | Ids, pendientes, historial, entregar, cancelar, duplicados |
| `SedeLocalTests` | 11 | Reserva todo o nada, aceptar y cancelar pedidos, entregar, venta directa |
| `ModeloVentasTests` | 13 | Registro de ventas (válidas e inválidas), ventas de un pedido entregado, montos, sedes participantes sin duplicar, cancelar pedidos |
| `EstadisticasTests` | 7 | Producto estrella (con y sin ventas), peores pedidos (orden, empates, traslado 0) |
| `AsignadorProveedoresTests` | 8 | Reparto local primero y luego la sede con más unidades; repetidos; inexistentes; sin unidades |
| `PersistenciaTests` | 4 | Guardar y cargar una sede completa |
| `PersistenciaCasosTests` | 10 | Archivos vacíos, dañados, datos inválidos, duplicados |
| `SemillaDatosTests` | 4 | Copia del inventario de ejemplo solo si la sede está vacía |
| `PersistenciaRecorridosTests` | 7 | Recorridos, motivo de cancelación e id de pedido en ventas sobreviven al reinicio; `sedes.json` |
| `GrafoTests` | 17 | La tabla del enunciado (13 lugares, 15 rutas), distancias y caminos de Dijkstra, Guanacaste aislado, tildes, alias, rutas inválidas, JSON inválido |
| `PlanificadorEntregasTests` | 8 | Orden voraz SJO: Heredia → Cartago → Limón = 220 min; consolidación; inalcanzables |
| `GestorRecorridosTests` | 8 | Recorrido completo (85 min), ventas registradas, rendimiento, errores, salidas 11:00 y 15:00 |
| `MensajeriaTests` | 11 | Sincronización al arrancar; reserva aceptada, confirmada, cancelada y rechazada; sede apagada (tiempo agotado); respuesta tardía que se cancela sola |
| `GestorPedidosDistribuidosTests` | 8 | Pedido local; pedido entre sedes (inventarios bajan en ambas); sin ruta (todo se libera); sin unidades; proveedor que rechaza; entradas inválidas; ids sin repetir |

**Ayudantes:**
- `RedDePrueba` tiene el JSON de las 15 rutas del enunciado, el grafo con alias y productos de prueba.
- `SedeDePrueba` arma una sede completa (sede, inventario global, `TransporteMemoria`, procesador, coordinador y gestor de pedidos) conectada a un `BusMemoria`. Con 2 o 3 de estas se simulan varias sedes **sin RabbitMQ**.
- `UtilPruebas.BuscarArchivoRepositorio` encuentra `datos_ejemplo/...` subiendo carpetas desde `bin/`.
