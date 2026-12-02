# 03 · ConviTEC.Logica (persona A)

Reglas de negocio de **una** sede. Esta capa no sabe nada de archivos, mensajes ni web. Diagrama: `docs/uml/img/04_logica.png`

---

## SedeLocal.cs → `SedeLocal`

**El objeto central de una sede.** Agrupa `Sede` (datos), `Inventario`, `Pedidos`, `Ventas` y `Estadisticas`. La API y la mensajería trabajan siempre sobre este objeto. También es el **candado** (`lock (sedeLocal)`) que evita que dos hilos lo modifiquen a la vez.

| Método | Qué hace |
|---|---|
| `ReservarDetalles(detalles)` | Reserva **todo o nada**: va reservando cada detalle y, si uno falla (sin stock o producto inexistente), libera los que ya reservó y devuelve `false` |
| `ConfirmarDetalles(detalles)` | Para cada detalle, `Inventario.ConfirmarReserva` (aquí baja el inventario) |
| `LiberarDetalles(detalles)` | Para cada detalle, `Inventario.LiberarReserva` |
| `AceptarPedido(pedido, detallesLocales)` | Agrega el pedido (queda Pendiente) y confirma la parte local |
| `RegistrarPedidoCancelado(pedido, reservados)` | Lo marca Cancelado, lo guarda en el historial y libera lo reservado |
| `EntregarPedido(id, minutos)` | Lo marca Entregado con su tiempo de traslado y registra sus ventas |
| `VenderDirecto(codigo, cantidad, fecha)` | Venta en mostrador: descuenta unidades libres y registra la venta (si falla el registro, devuelve las unidades) |

## InventarioLocal.cs → `InventarioLocal`

Inventario de la sede en un **`ArbolAVL<ItemInventario>`** por código.

| Método | Qué hace |
|---|---|
| `RegistrarProducto(producto, cant)` | Si no existe lo inserta; si existe, suma la cantidad |
| `Consultar(codigo)` | Busca en el AVL (null si no existe) |
| `AgregarUnidades(codigo, cant)` | Incorpora unidades (cant > 0) |
| `Reservar(codigo, cant)` | Si `Disponible >= cant`, aumenta `Reservada` y devuelve true; si no, false |
| `LiberarReserva` / `ConfirmarReserva` | Restan de `Reservada` (confirmar también resta de `Cantidad`); lanzan error si no había tanto reservado |
| `Descontar(codigo, cant)` | Resta unidades libres (venta en mostrador) |
| `ListarOrdenado()` | Recorrido en orden del AVL + MergeSort |

## InventarioGlobal.cs → `InventarioGlobal`

**La copia local del inventario de todas las sedes.** Se guarda en un `ArbolAVL<ProductoGlobal>`. Solo cambia por mensajes de sincronización (o por cambios del propio inventario).
- `ActualizarExistencia(producto, sede, disponible)`: crea el producto si es nuevo y actualiza la cantidad de esa sede.
- `ActualizarDesdeInventario(sede, inventarioLocal)`: copia todo lo disponible de un inventario (se usa con la propia sede).
- `Consultar`, `ListarCatalogo()` (ordenado por código) y `SedesConDisponibilidad(codigo, cant)`.

## GestorPedidos.cs → `GestorPedidos`

Tres estructuras:
- `pendientes : ListaDinamica` (se saca cualquier pedido cuando el recorrido lo entrega);
- `historial : ListaDinamica` (todos, en orden de registro);
- `porId : TablaHash` (buscar por id en O(1)).

| Método | Qué hace |
|---|---|
| `GenerarId(sede)` | `SEDE-` + (tamaño del historial + 1) con 4 dígitos, por ejemplo `LIB-0007` |
| `Agregar(pedido)` | Valida que el id no esté repetido; va al historial y, si está Pendiente, también a pendientes |
| `Buscar(id)` | Tabla hash |
| `ObtenerPendientes` / `ObtenerHistorial` / `ObtenerEntregados` | Devuelven **copias** (así nadie modifica la lista interna) |
| `MarcarEntregado(id, minutos)` | Lo saca de pendientes, cambia el estado y guarda el tiempo |
| `Cancelar(id)` | Lo saca de pendientes y lo marca Cancelado |

## RegistroVentas.cs → `RegistroVentas`

`ListaDinamica<Venta>`.
- `Registrar(venta)` valida código, cantidad > 0 y precio >= 0.
- `RegistrarPedidoEntregado(pedido, fecha)` crea una venta por detalle, con `IdPedido`.
- `ObtenerTodas()` devuelve una copia y `TotalIngresos()` suma los montos.

## Estadisticas.cs → `Estadisticas`

- **`ProductoEstrella()`**:
  1. Recorre todas las ventas y acumula en un `ArbolAVL<IngresoProducto>` (clave = código) unidades e ingresos.
  2. Recorre el árbol y devuelve el de mayor ingreso, o null si no hay ventas.
- **`PeoresPedidos(n)`**:
  1. Crea un `RendimientoPedido` por cada pedido entregado.
  2. Los ordena con **MergeSort** de menor a mayor rendimiento.
  3. Devuelve los n primeros.

## AsignadorProveedores.cs → `AsignadorProveedores`, `AsignacionProveedores`, `OpcionProveedor`

**Decide de qué sede sale cada unidad de un pedido.**
- `NormalizarSolicitud(lineas)`:
  - Valida que la lista no esté vacía, que haya códigos y que las cantidades sean > 0.
  - **Une productos repetidos** con una `TablaHash`.
  - Pone el **precio** del catálogo (local o global). Un producto inexistente lanza un error.
- `Asignar(detalles)`, para cada producto:
  1. Toma lo que pueda de la **sede local**.
  2. Si falta, arma la lista de las otras sedes que tienen ese producto (según el catálogo global), la ordena con MergeSort **de mayor a menor disponible** (`OpcionProveedor.CompareTo`) y va tomando de cada una.
  3. Si aún falta, `Completa = false` y el `Motivo` dice cuánto hay en toda la red.
- `AsignacionProveedores` guarda dos listas paralelas: `Sedes[i]` aporta `DetallesPorSede[i]`. `ObtenerDetallesDe(sede)` devuelve la parte de una sede.

> **Ejemplo:** Liberia pide 25 cafés y tiene 20. Resultado: LIB aporta 20 y SJO (la que más tiene) aporta 5.
