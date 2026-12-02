# 11 · Preguntas probables de la defensa (con respuesta corta)

## Estructuras de datos

**¿Por qué un AVL y no un árbol binario de búsqueda normal?**
Un BST normal se degenera en una lista si los códigos llegan ordenados (y los JSON se guardan ordenados): la búsqueda pasa a ser O(n). El AVL se rebalancea con rotaciones y garantiza O(log n).

**¿Por qué no un árbol por categorías?**
La operación más frecuente es buscar por código (reservar, confirmar, vender, sincronizar). En un árbol por categorías eso cuesta O(c + k), O(n) en el peor caso, y requeriría un índice extra. Está comparado en el documento de diseño (4,10 contra 3,20).

**¿Qué pasa si inserto un código que ya existe en el AVL?**
Se reemplaza el valor; no se duplica. `InventarioLocal.RegistrarProducto` suma la cantidad.

**¿Cómo funciona una rotación?**
Si un nodo queda con su subárbol izquierdo 2 niveles más alto, el hijo izquierdo sube y el nodo baja a su derecha (rotación derecha). Si el desbalance está en el nieto "de adentro", primero se rota el hijo (rotación doble).

**¿Cómo resuelve colisiones la tabla hash?**
Por encadenamiento: cada cubeta es una `ListaDinamica` de entradas.

**¿Por qué MergeSort y no QuickSort?**
Garantiza O(n log n) siempre (QuickSort puede llegar a O(n²)) y es estable: si dos pedidos tienen el mismo rendimiento, conservan su orden. Además, el desempate es por id.

**¿Por qué la ListaDinamica duplica su tamaño?**
Así agregar cuesta O(1) amortizado; si creciera de 1 en 1, cada inserción copiaría todo.

## Grafo y rutas

**¿Por qué matriz de adyacencia?**
Lo pide el enunciado. Además, con pocos lugares es simple y consultar si hay ruta entre i y j es O(1).

**¿Cómo representan que no hay ruta?**
Con 0 en la matriz. Es seguro porque todos los tiempos válidos son mayores que 0 (se valida al cargar).

**¿Qué complejidad tiene su Dijkstra?**
O(V²): en cada uno de los V pasos se busca el mínimo linealmente. Con pocos vértices no hace falta una cola de prioridad.

**¿Cómo detectan Guanacaste aislado?**
Después de Dijkstra, la distancia a los vértices del otro componente queda en infinito (`int.MaxValue`), así que `EsAlcanzable` devuelve false.

**¿El recorrido es el más corto posible?**
No necesariamente: es voraz (elige el más cercano en cada paso), tal como lo pide el enunciado.

**¿Qué es el tiempo de traslado de un pedido?**
El tiempo acumulado del recorrido cuando el vehículo llega a su destino. Con él se calcula el rendimiento (monto ÷ minutos).

**¿Qué pasa si cambian las sedes o las rutas en la defensa?**
Se editan `sedes.json` y `rutas.json`; no hay nombres de ciudades en el código. Los nombres con o sin tilde se reconocen igual.

## Mensajería y consistencia

**¿Una sede puede leer el inventario de otra?**
No. Solo recibe mensajes. Su catálogo global es una copia que se actualiza con `SincronizarInventario`.

**¿Qué pasa si dos sedes piden el mismo producto a la vez?**
La sede proveedora atiende un mensaje a la vez (`BasicQos(1)`) y dentro de un `lock`, así que la segunda reserva solo pasa si todavía hay disponible. Si no hay, se rechaza y la sede que pidió cancela su pedido.

**¿Qué pasa si una sede se cae en medio de un pedido?**
La sede que pide espera 8 s. Si no hay respuesta, cancela y libera lo local. Si la otra sede reserva más tarde, su respuesta llega "tarde" y el coordinador le envía `CancelarReserva`. No quedan reservas huérfanas.

**¿Por qué reservar primero y confirmar después?**
Para no descontar inventario de un pedido que al final podría cancelarse (por falta de ruta o porque otra sede no tiene). Es un *commit* en dos fases simplificado.

**¿Por qué RabbitMQ y no HTTP directo?**
Las colas son durables (los mensajes esperan si una sede está apagada), cada sede solo conoce el broker y escala mejor. HTTP quedó como alternativa para pruebas (documento de diseño: 4,55 contra 3,45).

**¿Cómo evitan que la API y el hilo de mensajes choquen?**
Todo acceso a la sede usa `lock (sedeLocal)`. Mientras se esperan las respuestas remotas no se retiene ese candado, para no bloquear a las otras sedes.

## Persistencia

**¿Usan base de datos?**
No: archivos JSON por sede. `System.Text.Json` solo se usa para leer y escribir; los datos pasan de inmediato a las estructuras propias.

**¿Qué pasa si el programa se cierra mientras guarda?**
`ArchivoJson.Escribir` escribe primero un `.tmp` y luego reemplaza el original, así que el archivo nunca queda a medias.

**¿Cómo se reconstruyen los pendientes al reiniciar?**
Se guarda el historial completo con el estado de cada pedido; al cargarlo, `GestorPedidos.Agregar` mete en la lista de pendientes los que están Pendiente.

## Interfaz y API

**¿Cómo se comunica el frontend con el backend?**
Por REST (`fetch` a `/api/...`). Cada sede sirve su propia página y solo muestra sus registros, excepto el catálogo global.

**¿Por qué no usan colecciones nativas en el JSON de la API?**
Las respuestas usan arreglos (permitidos). `Convertidor` pasa de `ListaDinamica` a arreglos.

**¿Cómo hace cada sede para tener colores distintos si es el mismo código?**
Todo el CSS usa variables (`var(--principal)`, `var(--fondo)`...). Al cargar, `cargarSede()` pide `/api/sede` y pone la clase `sede-LIB` (o `ALA`, `SJO`, `LIM`) en `<body>`. La regla `body.sede-LIB` redefine 5 variables y toda la página cambia de color. Es una sola página para las 4 sedes.

**¿Cómo se cambia el color de una sede?**
En `estilos.css`, sección 2, se editan las 5 líneas de esa sede. Si cambia `--principal`, se cambia también `--color-XXX` (sección 1), que es el color de la sede en el toldo.

**¿Qué es la franja de colores bajo el encabezado?**
El "toldo" de la cadena: un enlace por sede, generado desde `sedes.json` por `dibujarToldo()`. La sede actual se ve más ancha. Une visualmente a las 4 sedes como una sola cadena.

**¿Por qué no usaron un framework (React, Bootstrap...)?**
Para poder entender y explicar todo el código: HTML, CSS y JavaScript puros, sin compilación ni npm. Además, el curso prohíbe funciones flecha, y los frameworks las usan en todas partes.

**¿De dónde salen los íconos?**
Están dibujados en SVG dentro de `index.html` (`<symbol>`), y se reutilizan con `<use href="#icono-camion">`. El camión de la simulación usa el mismo símbolo.
