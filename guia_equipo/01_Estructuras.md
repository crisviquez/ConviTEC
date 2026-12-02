# 01 · ConviTEC.Estructuras (persona A)

Colecciones y algoritmos hechos por el equipo. **Ninguna otra capa usa `List<T>`, `Dictionary` ni `Sort()`**: usan estas clases. Solo se permiten arreglos nativos (`T[]`) como base.

Diagrama: `docs/uml/img/02_estructuras.png`

---

## ListaDinamica.cs → `ListaDinamica<T>`

**Para qué sirve:** es la "lista" de todo el proyecto. Por dentro es un arreglo que crece cuando se llena.

| Miembro | Qué hace | Complejidad |
|---|---|---|
| `datos : T[]`, `cantidad : int` | Arreglo interno (empieza con 4 espacios) y cuántos se usan | — |
| `Agregar(elemento)` | Si el arreglo está lleno llama a `Redimensionar()` (crea uno del doble y copia); luego pone el elemento al final | O(1) amortizado |
| `Obtener(i)` / `Establecer(i, x)` | Lee o cambia la posición i (valida el índice) | O(1) |
| `BuscarIndice(x)` | Recorre comparando con `object.Equals`; devuelve -1 si no está | O(n) |
| `EliminarEn(i)` | Corre a la izquierda todo lo que está después de i | O(n) |
| `ValidarIndice(i)` | Lanza `ArgumentOutOfRangeException` si i < 0 o i >= cantidad | O(1) |

**Por qué duplicar:** si creciera de 1 en 1, cada `Agregar` copiaría todo (O(n²) en total); duplicando, el costo promedio es O(1).

## Pila.cs → `Pila<T>` (LIFO)

Usa una `ListaDinamica` y trabaja siempre en el **final** (último en entrar, primero en salir).
- `Apilar`, `Desapilar` y `Tope`: O(1). Si está vacía, `Desapilar` y `Tope` lanzan `InvalidOperationException`.
- **Dónde se usa:** `ResultadoDijkstra.ObtenerCamino`, para invertir el camino que se reconstruye de destino a origen.

## Cola.cs → `Cola<T>` (FIFO)

Usa una `ListaDinamica`; encola al final y desencola el índice 0.
- `Desencolar` es O(n) porque corre los elementos. Es suficiente para los pocos mensajes en espera.
- **Dónde se usa:** `TransporteHttp`, el buzón de mensajes que llegan de otras sedes, para procesarlos en orden.

## TablaHash.cs + EntradaHash.cs → `TablaHash<TValor>`

**Para qué sirve:** buscar por una clave de texto en O(1) promedio.
- `cubetas`: arreglo de 16 `ListaDinamica<EntradaHash>` (encadenamiento: si dos claves caen en la misma cubeta, se ponen en la misma lista).
- `CalcularIndice(clave)`: hash = hash × 31 + carácter, se quita el signo con `& 0x7FFFFFFF` y se toma el módulo del número de cubetas.
- `Insertar`: si la clave ya existe, reemplaza el valor (no duplica).
- `Obtener` devuelve `default` (null) si no existe; también están `Contiene` y `Eliminar`.
- **Dónde se usa:** pedidos por id (`GestorPedidos`), índice nombre → número de vértice y alias del grafo, sedes caídas en `TransporteHttp`, estados del coordinador y unión de productos repetidos en `AsignadorProveedores`.

## ArbolAVL.cs + NodoAVL.cs → `ArbolAVL<TValor>`

**Para qué sirve:** es **la estructura jerárquica del catálogo** (requisito del enunciado). Es un árbol binario de búsqueda por clave (código de producto) que se mantiene balanceado.

| Miembro | Qué hace |
|---|---|
| `Insertar(clave, valor)` | Baja recursivamente (`InsertarNodo`) como en un BST. Si la clave ya existe, reemplaza el valor. Al volver de la recursión, `ActualizarAltura` y `Balancear` |
| `Balancear(nodo)` | balance = altura(izq) − altura(der). Si > 1, rotación a la derecha (o doble izquierda-derecha si el hijo izquierdo está cargado a la derecha). Si < −1, el caso espejo |
| `RotarDerecha(y)` / `RotarIzquierda(x)` | Reacomodan 3 punteros y recalculan alturas |
| `Buscar(clave)` | Iterativo: compara con `string.CompareOrdinal` y baja a la izquierda o a la derecha. Devuelve null si no está |
| `ObtenerValoresEnOrden()` | Recorrido en orden (izquierda, nodo, derecha), que da los valores **ordenados por clave** |
| `Altura`, `Cantidad` | Propiedades |

- **Complejidad:** buscar e insertar O(log n) garantizado (la altura del AVL es como máximo ~1,44·log₂ n).
- **Dónde se usa:** `InventarioLocal` (ItemInventario por código), `InventarioGlobal` (ProductoGlobal por código) y `Estadisticas.ProductoEstrella` (acumular ingresos por producto).

## MergeSort.cs → `MergeSort` (estático)

`Ordenar<T>(ListaDinamica<T>)`, donde T debe implementar `IComparable<T>`:
1. Copia la lista a un arreglo.
2. `OrdenarRango` divide recursivamente en mitades.
3. `Mezclar` une dos mitades ordenadas usando un arreglo temporal.
4. Copia el resultado de vuelta a la lista.

- O(n log n) siempre y **estable** (si dos elementos son iguales, conservan su orden).
- **Dónde se usa:**
  - `Estadisticas.PeoresPedidos`, que ordena `RendimientoPedido` de menor a mayor rendimiento.
  - `InventarioLocal.ListarOrdenado`, que ordena `ItemInventario` por código.
  - `AsignadorProveedores`, que ordena `OpcionProveedor` de mayor a menor disponibilidad.
