# 08 · Frontend (`src/ConviTEC.Web/wwwroot`) (persona C)

HTML, CSS y JavaScript puros, sin frameworks ni herramientas de compilación. Siguiendo las reglas del curso, en JS no se usan funciones flecha ni ternarios: los eventos usan funciones con nombre.

## Idea del diseño: "la fachada de la tienda"

Las 4 sedes tienen **la misma estructura** y cambian solo **los colores**:

| Sede | Inspiración | `--principal` | `--acento` | `--fondo` |
|---|---|---|---|---|
| Liberia (LIB) | Atardecer guanacasteco | `#A63D1C` terracota | `#E8892B` naranja | `#F5EEE6` arena |
| Alajuela (ALA) | Ciudad de los mangos | `#2E6B2F` verde hoja | `#F2B705` mango | `#F4F3E6` |
| San José (SJO) | Urbano, la capital | `#1D3A5F` azul profundo | `#8C96A3` gris piedra | `#EDF0F3` |
| Limón (LIM) | Caribe | `#0E6B6B` turquesa | `#F4C430` amarillo | `#E9F2F0` |

Lo que une a las 4 sedes como una sola cadena:
- **Rótulo:** el encabezado es una franja del color de la sede, con el logo (una tiendita en SVG) y el nombre en grande.
- **Toldo:** debajo del rótulo hay una franja con los 4 colores, uno por sede. La sede actual ocupa más espacio, y cada color es un enlace a esa sede.
- **Fuentes:** las mismas dos en todas las sedes. **Bricolage Grotesque** para títulos y cifras, y **Public Sans** para el texto. Public Sans tiene números del mismo ancho, así que los montos quedan alineados en las tablas.
- **Colores de estado comunes:** verde = entregado, ámbar = pendiente y rojo = cancelado, en todas las sedes.

**Jerarquía visual:** no todo es una tarjeta igual.
- Lo principal de cada pestaña va en un **panel** blanco: el formulario del pedido o el vehículo.
- El panel más importante lleva un **borde grueso** del color de la sede (`panel-destacado`).
- La información secundaria va en **bloques** directamente sobre el fondo, separados por una línea (`bloque`).
- El resultado del pedido se muestra como un **comprobante** (tiquete con borde punteado).
- El producto estrella se muestra como un bloque del color de la sede, con cifras grandes.

## index.html

- **Íconos SVG** (al inicio del `<body>`): un `<svg style="display:none">` con varios `<symbol>` (tienda, camión, reproducir, detener, reloj, buscar). Se usan así: `<svg class="icono"><use href="#icono-camion"></use></svg>`. Toman el color del texto que los rodea (`currentColor`).
- **Encabezado** (`header.rotulo`): `#tituloSede`, `#ubicacionSede`, la insignia `#estadoMensajeria` (con su texto en `#textoMensajeria`), `#proximaSalida` y el `#toldo`, que llena `app.js`.
- **Barra de pestañas:** cada botón tiene `data-seccion` con el id de la sección que muestra.
- **7 secciones** (`<section class="seccion">`). Cada una empieza con `cabecera-seccion` (título y una línea que explica para qué sirve). Solo una está visible; las demás tienen la clase `oculto`.
- Al final carga `js/grafo.js` y `js/app.js`.

## css/estilos.css

Está dividido en 13 secciones numeradas, cada una con un comentario:

1. **Variables comunes:** fuentes, grises, colores de estado, el color de cada sede para el toldo (`--color-LIB`...), medidas y un tema gris por defecto (mientras carga).
2. **Temas por sede:** `body.sede-LIB { ... }`, etc. Cada uno redefine solo 5 variables.
3. Base · 4. Encabezado y toldo · 5. Pestañas · 6. Títulos y bloques · 7. Paneles · 8. Formularios y botones · 9. Tablas y estados · 10. Comprobante · 11. Entregas (vehículo, simulación, grafo) · 12. Estadísticas · 13. Pantallas pequeñas.

**Cómo funciona el tema:** todo el CSS usa `var(--principal)`, `var(--fondo)`, etc., y nunca escribe el color directamente. Cuando `app.js` pone `class="sede-LIM"` en `<body>`, la regla `body.sede-LIM` cambia esas variables y toda la página toma los colores de Limón.

**Cambiar el color de una sede:** edite sus 5 líneas en la sección 2. Si cambia `--principal`, cambie también `--color-XXX` en la sección 1, para que el toldo coincida. `--principal` lleva texto blanco encima, así que debe ser oscuro (contraste de al menos 4.5:1).

**Agregar una sede nueva:** copie un bloque `body.sede-XXX` con el código nuevo, agregue `--color-XXX` y la regla `.toldo .toldo-XXX`. Si no lo hace, la sede funciona igual con el tema gris por defecto.

## js/app.js

| Función | Qué hace |
|---|---|
| `pedirJson(url)` / `enviarJson(url, cuerpo)` | `fetch` + JSON. Si la respuesta no es OK, lanza un `Error` con el `mensaje` que devolvió la API |
| `esc(texto)` | Escapa `< > & "` antes de meter texto en el HTML (evita inyección) |
| `colones(n)`, `fecha(iso)` | Formato `₡1 250` y fecha local de Costa Rica |
| `mostrarAviso(texto, esExito)` | Barra roja o verde arriba que se oculta sola a los 6 s |
| `llenarSelect(select, opciones)` | Llena un `<select>` **conservando la opción elegida** (sirve para el refresco automático) |
| `cargarSede()` | GET `/api/sede`: **pone la clase `sede-XXX` en `<body>` (tema de colores)**, llena el rótulo y la insignia de mensajería (el texto largo queda en `title`) y llama a `dibujarToldo` |
| `dibujarToldo()` | Un enlace `<a class="toldo-XXX">` por sede de `sedes.json`; la actual lleva la clase `actual` y su nombre completo |
| `cambiarPestana` / `activarPestana` / `cargarSeccion` | Muestran la sección, actualizan el `#hash` de la URL y cargan sus datos |
| `cargarFormularioPedido()` | Catálogo global → productos; `/api/rutas/destinos` → destinos marcados con minutos o "(sin ruta)". La primera vez propone el destino alcanzable más cercano |
| `agregarLineaPedido` / `quitarLineaPedido` / `dibujarLineasPedido` | El "carrito" del pedido (`estado.lineasPedido`); si un producto se repite, suma las cantidades |
| `realizarPedido()` / `htmlComprobante(pedido)` | POST `/api/pedidos`; muestra el mensaje en verde o rojo y el comprobante (pedido, estado, destino, sedes que aportan, productos y total) |
| `cargarEntregas()` | GET `/api/entregas`, `/plan` y `/recorridos` (y `/rutas/grafo` la primera vez). Llena el panel del vehículo, la siguiente parada, los pendientes, el plan y los recorridos, habilita o deshabilita botones y llama a `dibujarGrafo` |
| `iniciarRecorrido` / `entregarSiguiente` / `finalizarRecorrido` | POST a `/api/entregas/...` y luego recargan |
| `simularRecorrido` | Modo automático (1 min de ruta = 1 s). Si no hay recorrido, lo inicia. Repite: `animarTramo` mueve el vehículo por el camino que dio Dijkstra; al llegar, POST `/api/entregas/entregar` (lo mismo que el botón manual: ventas, tiempos). Termina cuando ya no hay destinos alcanzables. **Todo el cálculo sigue en el backend**; el frontend solo espera y dibuja |
| `animarTramo` | Bucle con `esperar(50)`: calcula los minutos transcurridos con `performance.now()`, llama a `colocarVehiculo` (grafo.js) y actualiza el reloj simulado (`horaSimulada` = salida + minutos) y la barra |
| `detenerSimulacion` | Pone `estado.simulacion.detener = true`; el tramo a medias no se entrega y el recorrido queda en curso |
| `esperar(ms)` | Promesa con `setTimeout` (función interna con nombre, sin flecha) |
| `cargarPedidos` / `cambiarFiltroPedidos` / `dibujarPedidos` | Historial con filtro por estado y motivo de cancelación |
| `cargarVentas`, `cargarInventario`, `cargarCatalogo`, `cargarEstadisticas` | Una tabla por pestaña (el producto estrella, como bloque destacado) |
| `buscarPorCodigo` | Con Enter, GET `/api/inventario/{codigo}` (búsqueda en el AVL) y resalta la fila |
| `agregarUnidades`, `venderEnMostrador`, `registrarProducto` | Formularios del inventario |
| `refrescarPeriodicamente` | Cada 15 s refresca el encabezado y las pestañas de consulta (catálogo, inventario, pedidos y ventas), para ver lo que llega por mensajes |
| `iniciar()` | Conecta todos los eventos, carga la sede y abre la pestaña del `#hash` (o la de pedido) |

## js/grafo.js

- `calcularPosiciones(vertices, aristas)` usa un **algoritmo de fuerzas**, porque `rutas.json` no trae coordenadas y las sedes pueden cambiar:
  - todos los lugares se repelen entre sí;
  - cada ruta actúa como un resorte cuyo largo ideal crece con los minutos;
  - una gravedad suave mantiene los componentes aislados cerca del centro.

  Hace 700 iteraciones y luego escala al tamaño del dibujo. Se calcula **una sola vez** (`posicionesGrafo`).
- `dibujarGrafo(contenedor, datos, marcas)` crea el SVG. **No escribe colores**: a cada elemento le pone una clase y el CSS (sección 11) le da el color del tema:
  - `arista` (gris) y `arista-camino` (camino a la siguiente parada, grueso y del color de la sede, calculado con `aristaEnCamino`);
  - `lugar`, `lugar-sede` (oscuro) y `lugar-destino` (ámbar);
  - `anillo-actual`: un anillo punteado donde está el vehículo.
- `puntoEnCamino` / `colocarVehiculo`: interpolan la posición entre los vértices del camino según los minutos de cada arista, y dibujan o mueven el vehículo. El vehículo es un círculo del color de la sede con el ícono `#icono-camion` encima (con `<use>`, el mismo símbolo del HTML).
