# 05 · ConviTEC.Grado: grafo, Dijkstra y entregas (persona B)

La carpeta se llama `src/ConviTEC.Grafo`, pero el proyecto y el namespace se llaman `ConviTEC.Grado`. Diagrama: `docs/uml/img/05_grafo_rutas.png`

---

## Grafo.cs

### `Grafo`

| Campo | Qué guarda |
|---|---|
| `vertices : ListaDinamica<string>` | Nombres de los lugares; la posición en la lista es su número |
| `indices : TablaHash<int>` | Nombre normalizado → número de vértice |
| `alias : TablaHash<string>` | Otros nombres, por ejemplo "LIB" → "Liberia (Sede)" (vienen de `sedes.json`) |
| `matriz : int[,]` | **Matriz de adyacencia**: `matriz[i, j]` = minutos de la ruta; **0 = no hay ruta** |

| Método | Qué hace |
|---|---|
| `Normalizar(texto)` | Quita tildes (descompone el texto Unicode y elimina las marcas), quita espacios y pasa a mayúsculas: "Cañas" → "CANAS" |
| `AgregarVertice(nombre)` | Si no existe, le da el siguiente número (y agranda la matriz si hace falta con `AsegurarCapacidad`, que duplica el tamaño y copia) |
| `AgregarArista(a, b, min)` | Valida minutos > 0 y que a ≠ b, y escribe `matriz[i,j]` y `matriz[j,i]` (**no dirigido**). Si ya existía, reemplaza el tiempo |
| `BuscarIndice(nombre)` | Busca el nombre normalizado en `indices` y, si no está, en `alias`; devuelve -1 si no existe |
| `ObtenerNombreOficial(nombre)` | "canas" → "Cañas" (como está en el JSON) |
| `RegistrarAlias(alias, vertice)` | Por ejemplo `RegistrarAlias("LIB", "Liberia (Sede)")` |
| `ObtenerAristas()` | Recorre solo la mitad superior de la matriz (j > i), para no repetir rutas; se usa para dibujar |
| `CargarDesdeJson(ruta)` / `CargarDesdeTexto(json)` | Lee el arreglo de `RutaDto` y llama a `AgregarArista` por cada ruta; errores de formato → `InvalidDataException` |
| **`Dijkstra(origen)`** | Ver abajo |

### Dijkstra paso a paso

```
distancias[i] = infinito, anteriores[i] = -1, visitados[i] = false
distancias[origen] = 0
repetir n veces:
    actual = vértice NO visitado con menor distancia      ← búsqueda lineal, O(n)
    si no hay (todos los que quedan son infinito) → terminar (el resto es inalcanzable)
    visitados[actual] = true
    para cada vecino con matriz[actual, vecino] > 0:
        si distancias[actual] + peso < distancias[vecino]:
            distancias[vecino] = distancias[actual] + peso
            anteriores[vecino] = actual
```

- Complejidad O(V²); con 13 lugares es instantáneo y no necesita cola de prioridad.
- Si la distancia queda en **infinito**, el lugar es **inalcanzable**: así se detecta que Liberia–Cañas es un componente aislado.

### `ResultadoDijkstra`

- `ObtenerDistancia(destino)`: minutos, o -1 si el destino no existe o es inalcanzable.
- `EsAlcanzable(destino)`.
- `ObtenerCamino(destino)`: sigue `anteriores` desde el destino hasta el origen metiendo cada vértice en una **Pila**; al sacarlos de la pila salen en orden origen → destino.

### Ejemplos verificados con pruebas

- LIB → Cañas = 65.
- SJO → Limón = **180**, pasando por Cartago, Paraíso y Turrialba (45 + 15 + 45 + 75); por Guápiles serían 190.
- ALA → Limón = 215.
- LIB → San José: inalcanzable.

---

## PlanificadorEntregas.cs

- **`CalcularSiguienteParada(ubicacionActual, pendientes)`** es **un paso** del algoritmo del enunciado:
  1. `Dijkstra(ubicacionActual)`.
  2. Para cada pedido pendiente, mira la distancia a su destino y elige la **menor**.
  3. Arma la `ParadaEntrega` con ese destino, sus minutos y el camino, y **agrupa todos los pedidos con el mismo destino** (compara por número de vértice, así que "Cartago" y "cartago" son el mismo).
  4. Devuelve null si ningún pendiente es alcanzable.
- **`Planificar(sedeOrigen, pendientes)`**: repite el paso anterior sobre una copia de la lista, quitando los pedidos entregados y moviendo la ubicación, hasta que no queda nada alcanzable. Acumula `TiempoTotal` y deja los que sobran en `PedidosInalcanzables`. **No modifica nada**; es la vista previa del plan.

## GestorRecorridos.cs

Las **salidas reales** del vehículo.

| Método | Qué hace |
|---|---|
| `ProximaSalida(ahora)` | Antes de las 11 → "11:00"; antes de las 15 → "15:00"; después → "11:00 (mañana)" |
| `IniciarRecorrido(ahora)` | Error si ya hay uno en curso o si no hay pendientes. Crea un `RecorridoEntrega` (id `SJO-R001`) en la ubicación de la sede |
| `CalcularSiguiente()` | `CalcularSiguienteParada` desde la ubicación actual |
| **`EntregarSiguiente(ahora)`** | 1) calcula el siguiente punto; 2) acumulado = tiempo total + minutos del tramo; 3) para cada pedido de la parada llama a `sede.EntregarPedido(id, acumulado)`, que lo marca entregado y **registra sus ventas**; 4) guarda la parada; 5) mueve el vehículo; 6) si ya no queda nada alcanzable, **finaliza** y el `TiempoTotal` queda registrado |
| `FinalizarRecorrido(ahora)` | Termina aunque queden pedidos (quedan para la próxima salida) |
| `PlanCompleto()` | `Planificar` desde la ubicación actual |
| `RecorridoActual` | El último recorrido si está En curso; si no, null |

> **Ejemplo (San José con pedidos a Heredia, Cartago ×2 y Turrialba):** Heredia (20′) → Cartago (85′ acumulados, entrega 2 pedidos) → Turrialba (145′). Tiempo total: 145 min. Esos minutos acumulados son el `TiempoTraslado` de cada pedido, y con ellos se calcula su rendimiento.
