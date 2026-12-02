# Guía personal de Kevin: Persona A

**Su rol:** construyó **la base del sistema**. Las colecciones propias, los datos, las reglas de una sede y los archivos JSON. Todo lo que hacen Felipe y Cris se apoya en su código.

**Sus proyectos:** `ConviTEC.Estructuras`, `ConviTEC.Modelo`, `ConviTEC.Logica`, `ConviTEC.Persistencia` + `datos_ejemplo/sedes.json` e inventarios + 112 pruebas.

**Su rama:** `feature/a-guias-estructuras-logica` (5 commits).

> Vuelva a [la guía general](2_Division_de_trabajo.md) si necesita el mapa completo del equipo.

---

## Contenido

1. [Ruta de estudio paso a paso](#1-ruta-de-estudio-paso-a-paso)
2. [Sus archivos de un vistazo](#2-sus-archivos-de-un-vistazo)
3. [ConviTEC.Estructuras, función por función](#3-convitecestructuras-función-por-función)
4. [ConviTEC.Modelo](#4-convitecmodelo)
5. [ConviTEC.Logica, función por función](#5-conviteclogica-función-por-función)
6. [ConviTEC.Persistencia, función por función](#6-convitecpersistencia-función-por-función)
7. [Datos de ejemplo](#7-datos-de-ejemplo)
8. [Sus pruebas](#8-sus-pruebas)
9. [Quién usa su código](#9-quién-usa-su-código)
10. [Ejercicios prácticos](#10-ejercicios-prácticos)
11. [Preguntas de defensa de su parte](#11-preguntas-de-defensa-de-su-parte)
12. [Lo que debe saber de las partes de los demás](#12-lo-que-debe-saber-de-las-partes-de-los-demás)
13. [Subir mi rama, paso a paso](#13-subir-mi-rama-paso-a-paso)
14. [Lista final](#14-lista-final)

---

## 1. Ruta de estudio paso a paso

Hágala en orden: cada paso se apoya en el anterior.

- [ ] **Paso 1.** Lea la [guía general](2_Division_de_trabajo.md), secciones 2 a 6.
- [ ] **Paso 2.** Abra `src/ConviTEC.Estructuras/ListaDinamica.cs` y lea la [sección 3.1](#31-listadinamicacs). Todo el proyecto usa esta lista.
- [ ] **Paso 3.** Lea `Pila.cs` y `Cola.cs` (son cortos: usan la lista por dentro).
- [ ] **Paso 4.** Lea `TablaHash.cs` + `EntradaHash.cs`. Dibuje en papel 16 cubetas y cómo caen 3 claves.
- [ ] **Paso 5.** Lea `ArbolAVL.cs` + `NodoAVL.cs`. **Dibuje** la inserción de `A, B, C` (provoca una rotación izquierda). Es lo más preguntado.
- [ ] **Paso 6.** Lea `MergeSort.cs` y ordene a mano `[5, 2, 4, 1]` con divide y mezcla.
- [ ] **Paso 7.** Corra: `dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~Estructuras"`.
- [ ] **Paso 8.** Lea los 10 archivos del Modelo ([sección 4](#4-convitecmodelo)). Fíjese en `ItemInventario.Disponible` y `RendimientoPedido`.
- [ ] **Paso 9.** Lea `InventarioLocal.cs` y `SedeLocal.cs` (reservar, confirmar, liberar).
- [ ] **Paso 10.** Lea `GestorPedidos.cs`, `RegistroVentas.cs` y `Estadisticas.cs`.
- [ ] **Paso 11.** Lea `InventarioGlobal.cs` y `AsignadorProveedores.cs` (el más complejo de su parte).
- [ ] **Paso 12.** Corra: `dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~Inventario|FullyQualifiedName~SedeLocal|FullyQualifiedName~Asignador"`.
- [ ] **Paso 13.** Lea los 7 archivos de Persistencia. Abra `data/LIB/inventario.json` (después de correr una sede) y compárelo con `ItemInventarioDto`.
- [ ] **Paso 14.** Haga los [ejercicios](#10-ejercicios-prácticos).
- [ ] **Paso 15.** Responda en voz alta las [preguntas](#11-preguntas-de-defensa-de-su-parte).
- [ ] **Paso 16.** Estudie la [sección 12](#12-lo-que-debe-saber-de-las-partes-de-los-demás) y explíquele su parte a Felipe y Cris (sesión cruzada 1).
- [ ] **Paso 17.** Suba su rama ([sección 13](#13-subir-mi-rama-paso-a-paso)).

---

## 2. Sus archivos de un vistazo

| Proyecto | Archivo | En una frase |
|---|---|---|
| Estructuras | `ListaDinamica.cs` | Arreglo que se duplica al llenarse; la "lista" de todo el proyecto |
| | `Pila.cs` | LIFO sobre la lista; invierte el camino de Dijkstra |
| | `Cola.cs` | FIFO sobre la lista; buzón de mensajes HTTP |
| | `TablaHash.cs`, `EntradaHash.cs` | Buscar por texto en O(1) promedio; encadenamiento |
| | `ArbolAVL.cs`, `NodoAVL.cs` | Catálogo jerárquico: árbol balanceado por código, O(log n) |
| | `MergeSort.cs` | Ordenamiento propio, O(n log n) y estable |
| Modelo | 10 archivos | Las "cosas" del dominio: producto, pedido, venta, recorrido… |
| Lógica | `SedeLocal.cs` | El objeto central de una sede (y su candado) |
| | `InventarioLocal.cs` | Inventario en AVL: reservar, confirmar, liberar, descontar |
| | `InventarioGlobal.cs` | Copia del inventario de todas las sedes |
| | `GestorPedidos.cs` | Pendientes, historial y búsqueda por id |
| | `RegistroVentas.cs` | Lista de ventas e ingresos |
| | `Estadisticas.cs` | Producto estrella y peores pedidos |
| | `AsignadorProveedores.cs` | Decide qué sede aporta cada unidad de un pedido |
| Persistencia | `ArchivoJson.cs` | Leer y escribir archivos de forma segura (`.tmp`) |
| | `DtosPersistencia.cs` | Clases planas para el JSON |
| | `AlmacenSede.cs` | Inventario, pedidos y ventas de una sede |
| | `AlmacenGlobal.cs` | `inventario_global.json` |
| | `AlmacenRecorridos.cs` | `recorridos.json` |
| | `SemillaDatos.cs` | Copia el inventario de ejemplo la primera vez |
| | `ConfiguracionRed.cs` | Lee `sedes.json` |

Diagramas: `docs/uml/img/02_estructuras.png`, `03_modelo.png`, `04_logica.png`, `08_persistencia.png`.

---

## 3. ConviTEC.Estructuras, función por función

**Idea clave:** el curso prohíbe `List<T>`, `Dictionary` y `.Sort()` en la lógica. Por eso usted hizo estas clases, y **ninguna otra capa usa colecciones nativas**. La única base nativa permitida es el **arreglo `T[]`**.

### 3.1 `ListaDinamica.cs`

**Qué es:** un arreglo que crece. Empieza con 4 espacios y, cuando se llena, crea uno del **doble** y copia.

| Método | Qué hace | Costo |
|---|---|---|
| `ListaDinamica()` | Crea el arreglo de 4 espacios, cantidad 0 | O(1) |
| `Cantidad` | Cuántos elementos hay (no el tamaño del arreglo) | O(1) |
| `EstaVacia()` | `Cantidad == 0` | O(1) |
| `Agregar(elemento)` | Si está lleno → `Redimensionar()` (doble y copia). Pone el elemento al final | O(1) amortizado |
| `Obtener(indice)` | Devuelve la posición; valida el índice | O(1) |
| `Establecer(indice, elemento)` | Reemplaza la posición; valida el índice | O(1) |
| `BuscarIndice(elemento)` | Recorre comparando con `object.Equals`; `-1` si no está | O(n) |
| `EliminarEn(indice)` | Corre a la izquierda todo lo que está después | O(n) |
| `ValidarIndice` (privado) | `ArgumentOutOfRangeException` si `i < 0` o `i >= Cantidad` | O(1) |

**Por qué duplicar y no crecer de 1 en 1:** si creciera de 1 en 1, cada `Agregar` copiaría todo, y n inserciones costarían O(n²). Duplicando, las copias suman como máximo ~2n, así que el costo **promedio** de cada `Agregar` es O(1) (eso es "amortizado").

### 3.2 `Pila.cs` (LIFO: último en entrar, primero en salir)

| Método | Qué hace |
|---|---|
| `Apilar(x)` | Agrega al final de la lista interna |
| `Desapilar()` | Quita y devuelve el último. Si está vacía: `InvalidOperationException` |
| `Tope()` | Mira el último sin quitarlo |
| `EstaVacia()`, `Cantidad` | Estado |

**Dónde se usa:** `ResultadoDijkstra.ObtenerCamino` (de Felipe). El camino se reconstruye **del destino hacia el origen** siguiendo `anteriores[]`. Al meterlo en la pila y sacarlo, sale **del origen al destino**.

### 3.3 `Cola.cs` (FIFO: primero en entrar, primero en salir)

| Método | Qué hace |
|---|---|
| `Encolar(x)` | Agrega al final |
| `Desencolar()` | Quita y devuelve el índice 0 (corre todo: O(n)) |
| `Frente()` | Mira el primero sin quitarlo |

**Dónde se usa:** `TransporteHttp` (de Felipe), el buzón de mensajes que llegan de otras sedes. Se procesan **en el orden de llegada**.
**Si preguntan por qué O(n) al desencolar:** hay pocos mensajes en espera, así que no vale la pena un arreglo circular. Podría mejorarse con un índice de inicio.

### 3.4 `TablaHash.cs` + `EntradaHash.cs`

**Qué es:** un diccionario propio con claves de texto. Busca en **O(1) promedio**.

| Parte | Qué hace |
|---|---|
| `cubetas` | Arreglo de 16 `ListaDinamica<EntradaHash>` (constructor por defecto `TablaHash() : this(16)`) |
| `EntradaHash` | Par `Clave` + `Valor` |
| `CalcularIndice(clave)` | `hash = hash * 31 + carácter` por cada letra; quita el signo con `& 0x7FFFFFFF`; `% cubetas.Length` |
| `Insertar(clave, valor)` | Si la clave ya existe en su cubeta, **reemplaza** el valor; si no, la agrega |
| `Obtener(clave)` | Recorre solo su cubeta; `default` (null) si no existe |
| `Contiene(clave)` | `true/false` |
| `Eliminar(clave)` | Quita la entrada; devuelve si existía |

**Colisiones:** se resuelven por **encadenamiento**: dos claves en la misma cubeta van en la misma lista.
**Por qué el 31:** es primo e impar, y reparte bien las claves de texto (es el mismo que usa Java en `String.hashCode`).
**Dónde se usa:** `GestorPedidos` (pedidos por id), `Grafo` (nombre → índice y alias), `TransporteHttp` (sedes caídas y URLs), el coordinador de reservas (estado por pedido) y `AsignadorProveedores` (unir productos repetidos).

### 3.5 `ArbolAVL.cs` + `NodoAVL.cs` (lo más preguntado)

**Qué es:** **la estructura jerárquica del catálogo** que pide el enunciado. Es un árbol binario de búsqueda por **código de producto** que se **mantiene balanceado**.

`NodoAVL` guarda `Clave`, `Valor`, `Izquierda`, `Derecha` y `Altura`.

| Método | Qué hace |
|---|---|
| `Insertar(clave, valor)` | Valida la clave y llama a `InsertarNodo(raiz, …)` |
| `InsertarNodo` (privado, recursivo) | Baja como en un BST (`string.CompareOrdinal`). Si la clave ya existe, **reemplaza el valor** y no cuenta un nodo nuevo. Al volver de la recursión: `ActualizarAltura` + `Balancear` |
| `Balancear(nodo)` | `balance = altura(izq) − altura(der)`. Si `> 1` está cargado a la izquierda; si `< −1`, a la derecha |
| `RotarDerecha(y)` / `RotarIzquierda(x)` | Reacomodan 3 punteros y recalculan alturas |
| `Buscar(clave)` | **Iterativo** (un `while`): izquierda si es menor, derecha si es mayor. `default` si no existe |
| `ObtenerValoresEnOrden()` | Recorrido **en orden** (izquierda, nodo, derecha), que da los valores **ordenados por código** |
| `Cantidad`, `Altura` | Propiedades |

**Los 4 casos de `Balancear`:**

| Caso | Cómo se detecta | Qué se hace |
|---|---|---|
| Izquierda-Izquierda | `balance > 1` y el hijo izquierdo cargado a su izquierda | `RotarDerecha(nodo)` |
| Izquierda-Derecha | `balance > 1` y el hijo izquierdo cargado a su **derecha** | `RotarIzquierda(hijo)` y luego `RotarDerecha(nodo)` |
| Derecha-Derecha | `balance < −1` y el hijo derecho cargado a su derecha | `RotarIzquierda(nodo)` |
| Derecha-Izquierda | `balance < −1` y el hijo derecho cargado a su **izquierda** | `RotarDerecha(hijo)` y luego `RotarIzquierda(nodo)` |

**Ejemplo para dibujar en la defensa** (insertar `AGU01`, `ARR01`, `CAF01`, que llegan ordenados):

```
Paso 1     Paso 2       Paso 3 (desbalance -2)     Después de RotarIzquierda
AGU01      AGU01        AGU01                            ARR01
              \            \                            /     \
             ARR01        ARR01                     AGU01     CAF01
                             \
                            CAF01
```

Sin AVL, los códigos ordenados formarían una "lista" inclinada y buscar costaría O(n). Con AVL, la altura es como máximo ~1,44·log₂(n), así que buscar e insertar cuestan **O(log n) garantizado**.

**Dónde se usa:** `InventarioLocal` (`ItemInventario` por código), `InventarioGlobal` (`ProductoGlobal` por código) y `Estadisticas.ProductoEstrella` (acumula ingresos por código).

### 3.6 `MergeSort.cs`

`Ordenar<T>(ListaDinamica<T> lista) where T : IComparable<T>`:
1. Copia la lista a un arreglo.
2. `OrdenarRango(inicio, fin)` divide recursivamente en mitades hasta tener 1 elemento.
3. `Mezclar` une dos mitades ordenadas con un arreglo temporal (toma siempre el menor de los dos frentes; si son iguales, toma el de la izquierda: por eso es **estable**).
4. Copia el resultado de vuelta a la lista.

**Costo:** O(n log n) **siempre** (QuickSort puede llegar a O(n²)), y O(n) de memoria extra.
**Dónde se usa:**
- `Estadisticas.PeoresPedidos`: rendimiento de menor a mayor.
- `InventarioLocal.ListarOrdenado`: por código.
- `AsignadorProveedores`: sedes de **mayor a menor** disponible (el `CompareTo` de `OpcionProveedor` está invertido).

---

## 4. ConviTEC.Modelo

Clases que **solo guardan datos**; casi no tienen lógica.

| Archivo | Qué representa | Lo que no puede olvidar |
|---|---|---|
| `Producto.cs` | Código, nombre, descripción, categoría, precio | `IComparable` por código |
| `Sede.cs` | Código, nombre, ubicación | Dos constructores |
| `ItemInventario.cs` | Un producto en el inventario de una sede | `Cantidad` (existencias), `Reservada` y **`Disponible = Cantidad − Reservada`** (calculada, no se guarda) |
| `DetallePedido.cs` | Una línea: código, cantidad, precio unitario | `MontoTotal = Cantidad × PrecioUnitario` |
| `Pedido.cs` | Un pedido completo + enum `EstadoPedido` (Pendiente, Entregado, Cancelado) | `CodigoDestino` es un **lugar del grafo** (no una sede); `SedesParticipantes` sin repetir (`AgregarSedeParticipante`); `TiempoTraslado` se llena al entregar; `Motivo` explica la cancelación; `MontoTotal` suma los detalles |
| `Venta.cs` | Una venta | `IdPedido` vacío = venta de mostrador |
| `ProductoGlobal.cs` | Producto del catálogo global + `ExistenciaSede` | `ActualizarExistencia(sede, cant)`, `ObtenerCantidad(sede)` (0 si no reportó), `CantidadTotal` |
| `IngresoProducto.cs` | Acumulador del producto estrella | `Sumar(cantidad, monto)` |
| `RendimientoPedido.cs` | Rendimiento de un pedido entregado | `Monto / TiempoTraslado`; si el tiempo es 0 usa `decimal.MaxValue` (el mejor); `CompareTo` de menor a mayor y desempata por id |
| `RecorridoEntrega.cs` | Una salida del vehículo + `ParadaRealizada` + enum `EstadoRecorrido` | Salida "11:00"/"15:00", `TiempoTotal`, `Paradas` (destino, minutos del tramo, acumulados, camino, ids) |

---

## 5. ConviTEC.Logica, función por función

**Idea clave:** reglas de **una** sede. Esta capa **no sabe** nada de archivos, mensajes ni web: por eso se puede probar sola.

### 5.1 `InventarioLocal.cs` (AVL de `ItemInventario`)

| Método | Qué hace | Errores |
|---|---|---|
| `RegistrarProducto(producto, cantidadInicial)` | Si no existe lo inserta; si existe, suma | Cantidad negativa |
| `Consultar(codigo)` | `Buscar` en el AVL; null si no existe | — |
| `AgregarUnidades(codigo, cantidad)` | Suma existencias | Producto inexistente; cantidad ≤ 0 |
| `Reservar(codigo, cantidad)` | Si `Disponible >= cantidad`: `Reservada += cantidad` y devuelve `true`. Si no, `false` | Producto inexistente |
| `LiberarReserva(codigo, cantidad)` | `Reservada -= cantidad` | "No hay suficientes unidades reservadas para liberar." |
| `ConfirmarReserva(codigo, cantidad)` | `Reservada -= cantidad` **y** `Cantidad -= cantidad` (aquí baja el inventario) | "…para confirmar." |
| `Descontar(codigo, cantidad)` | Venta de mostrador: resta unidades **libres** | "No hay suficientes unidades disponibles." |
| `ListarOrdenado()` | En orden del AVL + MergeSort | — |

**El ciclo de una unidad en un pedido:**

```
Disponible ──Reservar──► Reservada ──ConfirmarReserva──► sale del inventario (Cantidad baja)
                              │
                              └──LiberarReserva──► vuelve a Disponible
```

La reserva dura **solo los segundos** en que se procesa el pedido. Al aceptarse, las unidades salen del inventario. La **venta** se registra después, al entregar.

### 5.2 `SedeLocal.cs` (el objeto central)

Agrupa `Sede`, `Inventario`, `Pedidos`, `Ventas` y `Estadisticas`. **También es el candado:** la API y el hilo de mensajes hacen `lock (sedeLocal)` antes de tocarlo.

| Método | Qué hace |
|---|---|
| `ReservarDetalles(detalles)` | **Todo o nada:** reserva uno por uno; si uno falla, `LiberarDetalles(reservados)` y devuelve `false` |
| `ConfirmarDetalles(detalles)` | `ConfirmarReserva` de cada uno |
| `LiberarDetalles(detalles)` | `LiberarReserva` de cada uno |
| `AceptarPedido(pedido, detallesLocales)` | Lo agrega al gestor (queda Pendiente) y confirma la parte local |
| `RegistrarPedidoCancelado(pedido, reservados)` | Estado Cancelado, va al historial, libera lo reservado |
| `EntregarPedido(id, tiempoTraslado)` | `MarcarEntregado` + `RegistrarPedidoEntregado` (crea las ventas) |
| `VenderDirecto(codigo, cantidad, fecha)` | `Descontar` + registra la venta; si registrar falla, **devuelve las unidades** |

Así se ve el "todo o nada" en el código real:

```csharp
if (reservo == false)
{
    LiberarDetalles(reservados);   // deshace lo que ya había reservado
    return false;
}
reservados.Agregar(detalle);
```

### 5.3 `GestorPedidos.cs`

Tres estructuras para el mismo conjunto de pedidos:
- `pendientes`: una `ListaDinamica`. El recorrido saca cualquier pedido, no siempre el primero, así que **no** es una cola.
- `historial`: una `ListaDinamica` con todos, en orden.
- `porId`: una `TablaHash`, para buscar en O(1).

| Método | Qué hace |
|---|---|
| `GenerarId(sede)` | `SEDE-` + (historial + 1) con 4 dígitos: `LIB-0007` |
| `Agregar(pedido)` | Valida id no vacío ni repetido. Al historial; si está Pendiente, también a pendientes |
| `Buscar(id)` | Tabla hash |
| `ObtenerPendientes()` / `ObtenerHistorial()` / `ObtenerEntregados()` / `ObtenerPendientesPorDestino(d)` | Devuelven **copias** (nadie modifica la lista interna desde afuera) |
| `MarcarEntregado(id, minutos)` | Lo saca de pendientes, Entregado, guarda el tiempo. Error si no estaba pendiente |
| `Cancelar(id)` | Lo saca de pendientes, Cancelado |

### 5.4 `RegistroVentas.cs`

- `Registrar(venta)`: valida código, cantidad > 0 y precio ≥ 0.
- `RegistrarPedidoEntregado(pedido, fecha)`: **una venta por detalle**, con su `IdPedido`. Error si el pedido no está Entregado.
- `ObtenerTodas()` (copia) y `TotalIngresos()`.

### 5.5 `Estadisticas.cs`

- **`ProductoEstrella()`:**
  1. Recorre las ventas y acumula en un `ArbolAVL<IngresoProducto>` (clave = código).
  2. Recorre el árbol y devuelve el de **mayor ingreso**, o null si no hay ventas.
- **`PeoresPedidos(cantidad)`:**
  1. Crea un `RendimientoPedido` por cada pedido entregado.
  2. Los ordena con **MergeSort** de menor a mayor.
  3. Devuelve los primeros `cantidad`.

  Error si `cantidad ≤ 0`.

### 5.6 `InventarioGlobal.cs`

La **copia local** de lo que tiene cada sede (un `ArbolAVL<ProductoGlobal>`). Solo cambia por mensajes de sincronización o por cambios del propio inventario.

| Método | Qué hace |
|---|---|
| `ActualizarExistencia(producto, sede, disponible)` | Crea el producto si es nuevo y actualiza la cantidad de esa sede |
| `ActualizarDesdeInventario(sede, inventarioLocal)` | Copia todo lo disponible de un inventario (la propia sede) |
| `Consultar(codigo)` | Busca en el AVL |
| `ListarCatalogo()` | Ordenado por código |
| `SedesConDisponibilidad(codigo, cantidad)` | Sedes que tienen al menos esa cantidad |

### 5.7 `AsignadorProveedores.cs` (el más complejo)

Contiene tres clases:
- `AsignacionProveedores`: el resultado. `Sedes[i]` aporta `DetallesPorSede[i]`, más `Completa`, `Motivo` y `ObtenerDetallesDe(sede)`.
- `OpcionProveedor`: una sede y su disponible. Su `CompareTo` ordena de **mayor a menor**.
- `AsignadorProveedores`: el algoritmo.

**`NormalizarSolicitud(solicitados)`:**
1. La lista no puede estar vacía. Cada producto necesita código y una cantidad mayor que 0.
2. **Une productos repetidos** con una `TablaHash` (2 cafés + 3 cafés = 5 cafés).
3. Pone el **precio** del catálogo (local o global). Si el producto no existe en ninguna sede, da error.

**`Asignar(detalles)`**, para cada producto:
1. Toma lo que pueda de la **sede local** (evita mensajes innecesarios).
2. Si falta: arma las `OpcionProveedor` de las otras sedes según el catálogo global, las ordena con **MergeSort de mayor a menor** y va tomando de cada una.
3. Si aun así falta: `Completa = false` y `Motivo = "No hay unidades suficientes de X: se pidieron N y entre todas las sedes hay M."`

> **Ejemplo:** Liberia pide 25 cafés y tiene 20 → LIB aporta 20 y SJO (la que más tiene) aporta 5.

---

## 6. ConviTEC.Persistencia, función por función

**Patrón general:**
- **Guardar:** estructuras propias → DTO (con `List<T>`) → `JsonSerializer.Serialize` → `ArchivoJson.Escribir`.
- **Cargar:** `ArchivoJson.Leer` → `Deserialize<List<Dto>>` → **validar** → pasar **de inmediato** a AVL, listas y tabla hash.

`List<T>` existe solo aquí, porque `System.Text.Json` la necesita, y **nunca sale de esta capa**.

| Archivo | Funciones |
|---|---|
| `ArchivoJson.cs` | `Leer(ruta)`: null si no existe. **`Escribir(ruta, contenido)`**: crea la carpeta, escribe `archivo.tmp` y luego lo **mueve** encima del original. Si el programa se cae a mitad, el original queda intacto |
| `DtosPersistencia.cs` | `ItemInventarioDto`, `PedidoDto`, `DetallePedidoDto`, `VentaDto` (con `Motivo` e `IdPedido`) |
| `AlmacenSede.cs` | `GuardarTodo(sede)` / `CargarSede(sede)`, y por partes: `Guardar/CargarInventario`, `Guardar/CargarPedidos`, `Guardar/CargarVentas` |
| `AlmacenGlobal.cs` | `Guardar(global)` / `Cargar()`: una fila por (producto, sede, disponible) en `inventario_global.json` |
| `AlmacenRecorridos.cs` | `Guardar(recorridos)` / `Cargar()`: `recorridos.json`, incluido el que esté **en curso** |
| `SemillaDatos.cs` | `SembrarInventario(carpetaSede, carpetaEjemplo)`: si la sede no tiene inventario, copia el de `datos_ejemplo/<SEDE>/`. Devuelve si copió |
| `ConfiguracionRed.cs` | `CargarSedes(ruta)`: lee `sedes.json`, pone códigos en mayúsculas y rechaza vacíos o repetidos. `Buscar(sedes, codigo)`. `SedeConfigurada` = Sede + Vertice + Url |

**Validaciones de `CargarInventario`:**
- No se aceptan códigos vacíos, cantidades negativas, `Reservada > Cantidad` ni productos repetidos.
- Reconstruye el **AVL** y restaura cada `Reservada`.

**Errores:** un JSON dañado lanza `InvalidDataException` con la ruta del archivo; **no se ignora en silencio**.

**Archivos de una sede** (`data/<SEDE>/`):

| Archivo | Lo escribe |
|---|---|
| `inventario.json` | `AlmacenSede` |
| `pedidos.json` | `AlmacenSede` (historial completo con estado) |
| `ventas.json` | `AlmacenSede` |
| `inventario_global.json` | `AlmacenGlobal` |
| `recorridos.json` | `AlmacenRecorridos` |

**Cómo vuelven los pendientes al reiniciar:** se guarda el historial completo; al cargar, `GestorPedidos.Agregar` mete en `pendientes` los que tienen estado Pendiente.

---

## 7. Datos de ejemplo

- `datos_ejemplo/sedes.json`: las 4 sedes (código, nombre, provincia, **vértice** del grafo y URL). **De aquí salen las sedes; no hay ciudades escritas en el código.**
- `datos_ejemplo/<SEDE>/inventario.json`: inventario inicial que `SemillaDatos` copia la primera vez.

---

## 8. Sus pruebas

Corra todas las suyas:

```powershell
dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~Estructuras|FullyQualifiedName~ListaDinamica|FullyQualifiedName~Inventario|FullyQualifiedName~GestorPedidosTests|FullyQualifiedName~SedeLocal|FullyQualifiedName~ModeloVentas|FullyQualifiedName~Estadisticas|FullyQualifiedName~Asignador|FullyQualifiedName~Persistencia|FullyQualifiedName~Semilla"
```

| Archivo | Pruebas | Qué demuestra |
|---|---|---|
| `EstructurasTests` | 7 | Uso normal de lista, pila, cola, hash, AVL y MergeSort |
| `EstructurasCasosTests` | 13 | Vacíos, claves repetidas, índices inválidos, balanceo del AVL |
| `ListaDinamicaCasosTests` | 4 | Eliminar, buscar, duplicados, índices inválidos |
| `InventarioLocalTests` | 8 | Reservar, liberar, confirmar, descontar, errores |
| `InventarioGlobalTests` | 8 | Existencias por sede, catálogo ordenado |
| `GestorPedidosTests` | 8 | Ids, pendientes, historial, entregar, cancelar, duplicados |
| `SedeLocalTests` | 11 | Todo o nada, aceptar, cancelar, entregar, venta directa |
| `ModeloVentasTests` | 13 | Ventas válidas e inválidas, ventas de pedido, montos |
| `EstadisticasTests` | 7 | Estrella con y sin ventas, peores (orden, empates, traslado 0) |
| `AsignadorProveedoresTests` | 8 | Local primero, luego la que más tiene; repetidos; sin unidades |
| `PersistenciaTests` | 4 | Guardar y cargar una sede completa |
| `PersistenciaCasosTests` | 10 | Archivos vacíos, dañados, datos inválidos |
| `SemillaDatosTests` | 4 | Solo copia si la sede está vacía |
| `PersistenciaRecorridosTests` | 7 | Recorridos, motivo e id de pedido sobreviven al reinicio; `sedes.json` |
| `UtilPruebas.cs` | — | `BuscarArchivoRepositorio`: encuentra `datos_ejemplo/` subiendo carpetas desde `bin/` |

**Estilo de las pruebas** (regla del curso, sin lambdas):

```csharp
bool lanzo = false;
try
{
    inventario.AgregarUnidades("NOEXISTE", 5);
}
catch (ArgumentException)
{
    lanzo = true;
}
Assert.True(lanzo);
```

---

## 9. Quién usa su código

| Su clase | La usa | Para qué |
|---|---|---|
| `ListaDinamica`, `TablaHash` | **Todos** | Todas las colecciones |
| `Pila` | Felipe: `ResultadoDijkstra.ObtenerCamino` | Invertir el camino |
| `Cola` | Felipe: `TransporteHttp` | Buzón de mensajes |
| `SedeLocal.ReservarDetalles / ConfirmarDetalles / LiberarDetalles` | Felipe: `ProcesadorMensajes` | Cuando otra sede pide reservar, confirmar o cancelar |
| `SedeLocal.AceptarPedido / RegistrarPedidoCancelado` | Felipe: `GestorPedidosDistribuidos` | Final del flujo del pedido |
| `SedeLocal.EntregarPedido` | Felipe: `GestorRecorridos` | Cada parada del vehículo |
| `AsignadorProveedores` | Felipe: `GestorPedidosDistribuidos` | Repartir el pedido entre sedes |
| `InventarioGlobal.ActualizarExistencia` | Felipe: `ProcesadorMensajes` | Mensajes `SincronizarInventario` |
| `AlmacenSede`, `AlmacenGlobal`, `AlmacenRecorridos`, `SemillaDatos`, `ConfiguracionRed` | Cris: `ContextoSede` | Arrancar y guardar la sede |
| `InventarioLocal`, `RegistroVentas`, `Estadisticas` | Cris: controladores | Mostrar datos en la página |

---

## 10. Ejercicios prácticos

Hágalos en una rama de práctica que **no va a subir**: `git switch -c practica-kevin`. Al terminar: `git switch development` y `git branch -D practica-kevin`.

- [ ] **Romper el AVL a propósito.** En `Balancear`, cambie `return RotarDerecha(nodo);` por `return nodo;`. Corra `--filter "FullyQualifiedName~EstructurasCasos"` y vea qué prueba falla y por qué. Deshaga el cambio.
- [ ] **Medir la altura.** Escriba una prueba temporal que inserte `P001` a `P100` en orden y verifique `arbol.Altura <= 8` (log₂ 100 ≈ 6,6). Sin balanceo sería 100.
- [ ] **Todo o nada.** En `SedeLocalTests`, encuentre la prueba que reserva dos productos, donde el segundo falla, y explique por qué el primero vuelve a `Reservada = 0`.
- [ ] **Persistencia en vivo.** Corra una sede (`dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Http --Archivos:Datos C:\temp\prueba`). Haga una venta y abra `C:\temp\prueba\LIB\ventas.json`. Cierre, vuelva a abrir y compruebe que la venta sigue ahí.
- [ ] **JSON dañado.** Borre una llave `}` de ese `inventario.json` y arranque la sede: lea el error de `InvalidDataException`.
- [ ] **Asignador a mano.** Con el catálogo de la página, calcule qué sedes aportarían 40 aguas pedidas desde Limón, y luego compruébelo haciendo el pedido.

---

## 11. Preguntas de defensa de su parte

Respóndalas **en voz alta sin mirar**. Luego compare.

**1. ¿Por qué un AVL y no un BST normal?**
Un BST se degenera en una lista si los códigos llegan ordenados (y los JSON se guardan ordenados). Buscar pasaría a O(n). El AVL rota para mantener la altura en O(log n).

**2. ¿Por qué no un árbol por categorías?**
La operación más frecuente es buscar por código (reservar, confirmar, vender, sincronizar). Por categorías costaría O(c + k), O(n) en el peor caso, y necesitaría otro índice. Está comparado en el documento de diseño (4,10 contra 3,20).

**3. Explique una rotación derecha.**
El hijo izquierdo `x` sube; el nodo `y` baja a la derecha de `x`; el subárbol derecho de `x` pasa a ser el izquierdo de `y`. Se recalcula primero la altura de `y` (que quedó abajo) y luego la de `x`.

**4. ¿Cuándo hace falta una rotación doble?**
Cuando el desbalance está en el nieto "de adentro" (izquierda-derecha o derecha-izquierda). Primero se rota el hijo, para convertirlo en el caso simple.

**5. ¿Qué pasa si inserto un código que ya existe?**
`InsertarNodo` reemplaza el valor y no aumenta `Cantidad`. `InventarioLocal.RegistrarProducto` suma las unidades.

**6. ¿Cómo resuelve las colisiones la tabla hash?**
Por encadenamiento: cada cubeta es una `ListaDinamica` de entradas.

**7. ¿Por qué MergeSort y no QuickSort?**
O(n log n) siempre (QuickSort puede llegar a O(n²)) y estable. Además, `RendimientoPedido` desempata por id.

**8. ¿Qué es O(1) amortizado en `ListaDinamica`?**
Casi todas las inserciones son O(1). Cada vez que se llena, se copia todo al doble, pero esas copias suman ~2n en total, así que el promedio sigue siendo O(1).

**9. ¿Qué diferencia hay entre Cantidad, Reservada y Disponible?**
`Cantidad` = existencias; `Reservada` = apartadas mientras se procesa un pedido; `Disponible = Cantidad − Reservada` (calculada).

**10. ¿Por qué reservar y luego confirmar, en vez de descontar de una vez?**
Porque el pedido aún puede cancelarse (otra sede no tiene, no responde o no hay ruta). Si se descontara de una vez, habría que "devolver" unidades. Reservar las aparta sin perderlas.

**11. ¿Qué significa "todo o nada" en `ReservarDetalles`?**
Si un producto no se puede reservar, se liberan los que ya se reservaron y devuelve `false`. Nunca queda una reserva parcial.

**12. ¿Por qué `pendientes` es una lista y no una cola?**
El recorrido entrega primero el destino **más cercano**, no el pedido más antiguo, así que hay que sacar de cualquier posición.

**13. ¿Para qué la tabla hash en `GestorPedidos`?**
Para buscar un pedido por id en O(1) cuando llega un mensaje o se entrega.

**14. ¿Usan base de datos?**
No: JSON por sede. `System.Text.Json` solo lee y escribe; los datos pasan a las estructuras propias.

**15. ¿Qué pasa si se va la luz mientras se guarda?**
`ArchivoJson.Escribir` escribe un `.tmp` y luego lo mueve. El original nunca queda a medias.

**16. ¿Por qué hay `List<T>` en `DtosPersistencia`?**
`System.Text.Json` la necesita para serializar. Solo vive en esa capa; al cargar se convierte de inmediato.

**17. ¿Cómo decide el asignador qué sede aporta?**
Primero la local; luego las demás ordenadas con MergeSort de mayor a menor disponible según el catálogo global.

**18. ¿Cómo se calcula el producto estrella?**
Acumula unidades × precio por código en un AVL y elige el mayor ingreso.

**19. ¿Y los peores pedidos?**
Rendimiento = monto ÷ minutos de traslado. Se ordena con MergeSort de menor a mayor y se toman los primeros N. Traslado 0 = mejor posible.

**20. ¿Cómo se agrega una sede nueva sin tocar código?**
Se agrega a `sedes.json` (y su vértice a `rutas.json`); `ConfiguracionRed` la lee al arrancar.

---

## 12. Lo que debe saber de las partes de los demás

### De Felipe (grafo y mensajería)
- **Grafo:** matriz de adyacencia `int[,]`; `0` = no hay ruta; no dirigido (`matriz[i,j] = matriz[j,i]`). Los nombres se normalizan (sin tildes, mayúsculas), así que "Cañas" y "canas" son lo mismo. `sedes.json` agrega alias como "LIB".
- **Dijkstra:** arreglos `distancias`, `anteriores` y `visitados`; busca el mínimo de forma lineal: **O(V²)**. Infinito = inalcanzable, y así se detecta Guanacaste aislado.
- **Recorrido:** voraz. En cada parada, el destino pendiente más cercano. Agrupa los pedidos del mismo lugar. Salidas a las 11:00 y 15:00.
- **Mensajes:** `SolicitarReserva` → `RespuestaReserva` → `ConfirmarReserva` o `CancelarReserva`; `SincronizarInventario`; `SolicitarSincronizacion`.
- **Coordinador:** espera hasta 8 s. Si una respuesta llega tarde y era aceptación, le manda `CancelarReserva`.
- **RabbitMQ:** exchange `convitec.sedes`, una cola durable por sede (`sede.LIB`…), `BasicQos(1)` = un mensaje a la vez.

### De Cris (web, interfaz y documentación)
- `ContextoSede.Crear` arma todo en orden: sedes → semilla → **sus almacenes** → grafo → recorridos → transporte → gestores. Después de cada cambio llama a `Guardar()`, que escribe sus 5 JSON dentro de `lock`.
- La API tiene 23 endpoints. Los errores devuelven 400 con `{mensaje}`; `Convertidor` pasa sus `ListaDinamica` a arreglos.
- La página es HTML + CSS + JS sin frameworks. Cada sede tiene su color: `app.js` pone la clase `sede-LIB` en `<body>` y el CSS cambia 5 variables.
- 164 pruebas con xUnit; `SedeDePrueba` y `BusMemoria` simulan varias sedes sin RabbitMQ.

---

## 13. Subir mi rama, paso a paso

**Qué va a subir:** las guías de su parte. El código ya está en `main` desde antes.

| Commit | Archivo | Mensaje |
|---|---|---|
| 1 | `guia_equipo/01_Estructuras.md` | `Docs: guía de las estructuras de datos propias` |
| 2 | `guia_equipo/02_Modelo.md` | `Docs: guía del modelo de datos` |
| 3 | `guia_equipo/03_Logica.md` | `Docs: guía de la lógica de una sede` |
| 4 | `guia_equipo/04_Persistencia.md` | `Docs: guía de la persistencia en JSON` |
| 5 | `guias/2A_Persona_A_Kevin.md` | `Docs: guía de estudio de la persona A` |

**Antes de empezar:**
- [ ] Cris ya creó la rama `development` en GitHub (paso 0 del plan).
- [ ] Ya recibió de Cris un `.zip` con esos 5 archivos.
- [ ] Felipe ya unió su rama (no es obligatorio, pero así sigue el orden del plan).

Elija **una** de las dos formas.

### Forma A: con la terminal (recomendada)

**A1. Tener el repositorio al día**
- [ ] Si **no** tiene el repositorio en su computadora:
  ```powershell
  git clone https://github.com/crisviquez/KFC.git
  cd KFC
  ```
- [ ] Si **ya** lo tiene:
  ```powershell
  cd ruta\a\KFC
  git status
  ```
  Si `git status` muestra cambios suyos sin guardar, guárdelos primero o pregunte a Cris.
- [ ] Revise que Git use **su** nombre y correo (los que usa en GitHub):
  ```powershell
  git config user.name
  git config user.email
  ```
  Si no son los suyos:
  ```powershell
  git config user.name "Kevin"
  git config user.email "el-correo-de-su-cuenta@ejemplo.com"
  ```

**A2. Crear su rama desde `development`**
```powershell
git fetch origin
git switch development
git pull
git switch -c feature/a-guias-estructuras-logica
```
- [ ] `git branch` debe mostrar `* feature/a-guias-estructuras-logica`.

**A3. Copiar los archivos**
- [ ] Descomprima el `.zip` de Cris dentro de la carpeta `KFC`, de modo que queden así:
  ```
  KFC/guia_equipo/01_Estructuras.md
  KFC/guia_equipo/02_Modelo.md
  KFC/guia_equipo/03_Logica.md
  KFC/guia_equipo/04_Persistencia.md
  KFC/guias/2A_Persona_A_Kevin.md
  ```
- [ ] `git status` debe mostrarlos en rojo como "untracked" y **nada más**.

**A4. Un commit por archivo**
```powershell
git add guia_equipo/01_Estructuras.md
git commit -m "Docs: guía de las estructuras de datos propias"

git add guia_equipo/02_Modelo.md
git commit -m "Docs: guía del modelo de datos"

git add guia_equipo/03_Logica.md
git commit -m "Docs: guía de la lógica de una sede"

git add guia_equipo/04_Persistencia.md
git commit -m "Docs: guía de la persistencia en JSON"

git add guias/2A_Persona_A_Kevin.md
git commit -m "Docs: guía de estudio de la persona A"
```
- [ ] `git log --oneline -5` debe mostrar sus 5 commits.

> **Importante:** use siempre `git add <archivo>`, **nunca** `git add .`, para no subir algo por error.

**A5. Subir la rama**
```powershell
git push -u origin feature/a-guias-estructuras-logica
```
Si pide usuario y contraseña, GitHub ya no acepta la contraseña normal. Inicie sesión desde la ventana que abre Git (Git Credential Manager) o use un *token*.

**A6. Abrir el Pull Request**
- [ ] Entre a https://github.com/crisviquez/KFC. Aparece un aviso amarillo **"Compare & pull request"**: púlselo.
- [ ] **Cambie `base: main` por `base: development`.** Es el paso que más se olvida.
- [ ] Título: `Guías de la persona A: estructuras, modelo, lógica y persistencia`.
- [ ] Descripción: la tabla de los 5 commits de arriba.
- [ ] A la derecha, en **Reviewers**, elija a **Cris** y pulse **Create pull request**.

**A7. Después de que Cris apruebe**
- [ ] Pulse **Merge pull request** → **Confirm merge** (o deje que lo haga Cris).
- [ ] Pulse **Delete branch** (borra la rama en GitHub; el historial se queda).
- [ ] En su computadora:
  ```powershell
  git switch development
  git pull
  git branch -d feature/a-guias-estructuras-logica
  ```

### Forma B: solo con la página de GitHub (sin terminal)

- [ ] Entre a https://github.com/crisviquez/KFC con **su** cuenta.
- [ ] Arriba a la izquierda, en el botón de ramas (dice `main`), elija **`development`**.
- [ ] En el mismo botón, escriba `feature/a-guias-estructuras-logica` y pulse **"Create branch … from development"**.
- [ ] Verifique que arriba diga su rama nueva.
- [ ] **Commit 1:**
  - **Add file → Create new file**.
  - En el nombre escriba `guia_equipo/01_Estructuras.md` (la `/` crea la carpeta).
  - Pegue el contenido del archivo.
  - Abajo, en el mensaje, escriba `Docs: guía de las estructuras de datos propias`.
  - Elija **"Commit directly to the feature/a-… branch"** y pulse **Commit changes**.
- [ ] **Commits 2 a 5:** repita lo mismo con cada archivo y su mensaje (vea la tabla de arriba).
- [ ] Vaya a **Pull requests → New pull request**, con base **`development`** y compare **`feature/a-guias-estructuras-logica`**.
- [ ] Siga desde el paso A6.

### Si algo sale mal

| Problema | Solución |
|---|---|
| `fatal: invalid reference: development` | Cris aún no creó `development`. Avísele |
| Hice commit en la rama equivocada | No haga push. Avise a Cris con la salida de `git log --oneline -3` |
| `rejected … (fetch first)` al hacer push | `git pull --rebase` y vuelva a hacer push |
| El PR dice "Can't automatically merge" | No debería pasar (nadie más toca esos archivos). Avise a Cris antes de tocar nada |
| Los commits salen con otro nombre | Revise `git config user.email`: debe ser el correo de su cuenta de GitHub |

---

## 14. Lista final

- [ ] Hice los 17 pasos de la [ruta de estudio](#1-ruta-de-estudio-paso-a-paso).
- [ ] Puedo dibujar una inserción con rotación en el AVL sin mirar.
- [ ] Puedo explicar reservar → confirmar o liberar con el código abierto.
- [ ] Respondo las 20 preguntas de la [sección 11](#11-preguntas-de-defensa-de-su-parte).
- [ ] Sé lo básico de Felipe y Cris ([sección 12](#12-lo-que-debe-saber-de-las-partes-de-los-demás)).
- [ ] Mi PR está unido a `development` y tengo al menos 5 commits nuevos en GitHub.
