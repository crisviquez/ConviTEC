# 04 · ConviTEC.Persistencia (persona A)

Guardar y cargar los archivos JSON **de una sede**. Diagrama: `docs/uml/img/08_persistencia.png`

**Patrón general:**
- **Guardar:** estructuras propias → DTO (clases simples con `List<T>`) → `JsonSerializer.Serialize` → `ArchivoJson.Escribir`.
- **Cargar:** `ArchivoJson.Leer` → `JsonSerializer.Deserialize<List<Dto>>` → validar → convertir **de inmediato** a las estructuras propias.

`List<T>` solo existe aquí porque `System.Text.Json` la necesita; nunca sale de esta capa.

| Archivo | Qué hace |
|---|---|
| `ArchivoJson.cs` | `Leer(ruta)` devuelve null si el archivo no existe. `Escribir(ruta, texto)` crea la carpeta si falta, escribe un `.tmp` y luego lo **mueve** sobre el original: si el programa se cae a mitad, el archivo viejo queda intacto |
| `DtosPersistencia.cs` | `ItemInventarioDto`, `PedidoDto`, `DetallePedidoDto`, `VentaDto` |
| `AlmacenSede.cs` | Inventario, pedidos y ventas de una sede (ver abajo) |
| `AlmacenGlobal.cs` | `inventario_global.json`: una fila por (producto, sede, disponible) |
| `AlmacenRecorridos.cs` | `recorridos.json`: recorridos con sus paradas, incluido el que esté en curso |
| `SemillaDatos.cs` | `SembrarInventario(carpetaSede, carpetaEjemplo)`: si la sede no tiene inventario, copia el de `datos_ejemplo/<SEDE>/`. Devuelve si copió algo |
| `ConfiguracionRed.cs` | `CargarSedes(ruta)` lee `sedes.json` y valida códigos vacíos o repetidos (pone el código en mayúsculas). `Buscar(sedes, codigo)`. `SedeConfigurada` = Sede + Vertice + Url |

## AlmacenSede en detalle

- `GuardarTodo(sede)`: guarda inventario, pedidos y ventas.
- `CargarSede(sede)`: carga los tres y crea un `SedeLocal` nuevo con ellos.
- `CargarInventario()`:
  - Valida que no haya códigos vacíos, cantidades negativas, `Reservada > Cantidad` ni productos repetidos.
  - Reconstruye el **AVL** registrando cada producto y restaurando su `Reservada`.
- `CargarPedidos()`: convierte cada `PedidoDto` en un `Pedido` (estado, motivo, detalles y sedes) y lo agrega al `GestorPedidos`. Los pendientes se reconstruyen solos según su estado.
- `CargarVentas()`: recrea cada `Venta` con su `IdPedido`.
- **Errores:** un JSON dañado o un dato inválido lanza `InvalidDataException` con la ruta del archivo; no se ignora en silencio.
