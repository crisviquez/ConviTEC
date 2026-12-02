# Guía personal de Cris: Persona C

**Su rol:** construyó **lo visible y lo que lo une todo**:
- la API REST que conecta la página con la lógica de Kevin y Felipe;
- la página web con un tema de color por sede;
- el arranque de cada sede (`ContextoSede`);
- el proyecto de pruebas, el script para levantar las sedes y toda la documentación (README, UML, documento de diseño, guías).

**Sus proyectos y archivos:** `ConviTEC.Web` (Program, Servicios, Dtos, Controllers, wwwroot), `tests/ConviTEC.Tests.csproj`, `ConviTEC.sln`, `scripts/iniciar_sedes.ps1`, `README.md`, `INSTRUCCIONES.md`, `COMO_EJECUTAR.md`, `docs/`, `guia_equipo/`, `guias/`.

**Sus ramas:** crea `development` y sube `feature/c-frontend-temas` y `feature/c-docs-guias`. También **coordina** el PR final a `main`.

> Vuelva a [la guía general](2_Division_de_trabajo.md) si necesita el mapa completo del equipo.

---

## Contenido

1. [Ruta de estudio paso a paso](#1-ruta-de-estudio-paso-a-paso)
2. [Sus archivos de un vistazo](#2-sus-archivos-de-un-vistazo)
3. [Cómo arranca una sede: Program y Servicios](#3-cómo-arranca-una-sede-program-y-servicios)
4. [Dtos](#4-dtos)
5. [Controladores y API REST](#5-controladores-y-api-rest)
6. [La página web](#6-la-página-web)
7. [Pruebas](#7-pruebas)
8. [Script y documentación](#8-script-y-documentación)
9. [Ejercicios prácticos](#9-ejercicios-prácticos)
10. [Preguntas de defensa de su parte](#10-preguntas-de-defensa-de-su-parte)
11. [Lo que debe saber de las partes de los demás](#11-lo-que-debe-saber-de-las-partes-de-los-demás)
12. [Subir sus ramas y coordinar a los demás, paso a paso](#12-subir-sus-ramas-y-coordinar-a-los-demás-paso-a-paso)
13. [Lista final](#13-lista-final)

---

## 1. Ruta de estudio paso a paso

- [ ] **Paso 1.** Lea la [guía general](2_Division_de_trabajo.md) completa (usted coordina las ramas).
- [ ] **Paso 2.** Lea `Program.cs` y `Servicios/OpcionesSede.cs` ([sección 3](#3-cómo-arranca-una-sede-program-y-servicios)).
- [ ] **Paso 3.** Lea `Servicios/ContextoSede.cs` despacio: ahí se juntan **todas** las partes del proyecto.
- [ ] **Paso 4.** Arranque una sede con un punto de interrupción en `ContextoSede.Crear` (F5 en VS Code) y recórrala paso a paso.
- [ ] **Paso 5.** Lea `Dtos/` y `ControladorBase.cs`.
- [ ] **Paso 6.** Lea los 9 controladores; para cada uno, pruebe un endpoint en el navegador (por ejemplo, http://127.0.0.1:5003/api/catalogo).
- [ ] **Paso 7.** Lea `wwwroot/index.html` y `css/estilos.css` ([sección 6](#6-la-página-web)). Cambie un color de una sede, recargue y deshaga.
- [ ] **Paso 8.** Lea `js/app.js` por bloques (los comentarios `// ---------- …` los separan).
- [ ] **Paso 9.** Lea `js/grafo.js` y pruebe **Simular recorrido**.
- [ ] **Paso 10.** Corra las 164 pruebas y lea la tabla de la [sección 7](#7-pruebas).
- [ ] **Paso 11.** Lea `scripts/iniciar_sedes.ps1` y `COMO_EJECUTAR.md`; levante las 4 sedes.
- [ ] **Paso 12.** Repase `docs/uml/README.md` y el documento de diseño (las alternativas y la comparativa).
- [ ] **Paso 13.** Haga los [ejercicios](#9-ejercicios-prácticos).
- [ ] **Paso 14.** Responda en voz alta las [preguntas](#10-preguntas-de-defensa-de-su-parte).
- [ ] **Paso 15.** Estudie la [sección 11](#11-lo-que-debe-saber-de-las-partes-de-los-demás) y explique su parte en la sesión cruzada 3.
- [ ] **Paso 16.** Haga el plan de ramas completo ([sección 12](#12-subir-sus-ramas-y-coordinar-a-los-demás-paso-a-paso)).

---

## 2. Sus archivos de un vistazo

| Archivo | En una frase |
|---|---|
| `Program.cs` | Punto de entrada: lee opciones, arma la sede y elige el puerto |
| `appsettings.json` | Valores por defecto (sede, transporte, RabbitMQ, carpetas, `TiempoEsperaMs` = 8000) |
| `Servicios/OpcionesSede.cs` | Lee la configuración y convierte rutas relativas en absolutas |
| `Servicios/ContextoSede.cs` | **Arma una sede completa** y guarda los JSON tras cada cambio |
| `Dtos/SolicitudesApi.cs` | Lo que manda el navegador |
| `Dtos/RespuestasApi.cs` | Lo que devuelve la API (con arreglos) |
| `Dtos/Convertidor.cs` | Estructuras propias → respuestas |
| `Controllers/ControladorBase.cs` | Base común: `Contexto` y `Error(mensaje)` |
| `Controllers/*Controller.cs` (9) | Los 23 endpoints |
| `wwwroot/index.html` | Estructura de la página, pestañas e íconos SVG |
| `wwwroot/css/estilos.css` | Estilos: base común + un tema por sede |
| `wwwroot/js/app.js` | Toda la lógica de la página |
| `wwwroot/js/grafo.js` | Dibujo SVG del grafo y del camión |
| `tests/ConviTEC.Tests/ConviTEC.Tests.csproj` | Proyecto xUnit que referencia todos los módulos |
| `ConviTEC.sln` | Solución con los 8 proyectos |
| `scripts/iniciar_sedes.ps1` | Abre las sedes (y RabbitMQ) con un comando |
| `README.md`, `INSTRUCCIONES.md`, `COMO_EJECUTAR.md` | Documentación del repositorio |
| `docs/uml/`, `docs/capturas/`, `docs/Documento_de_Diseno_ConviTEC.docx` | Diagramas, capturas y documento de diseño |
| `guia_equipo/`, `guias/` | Guías del equipo |

Diagramas: `docs/uml/img/01_vista_general.png`, `09_web.png`, `11_despliegue.png`.

---

## 3. Cómo arranca una sede: Program y Servicios

### 3.1 `Program.cs`

1. Crea el `WebApplicationBuilder`, que lee `appsettings.json` **y** los argumentos (`--Sede LIB`, `--Transporte Http`, `--Archivos:Datos …`).
2. `OpcionesSede.Leer` toma la sede, el transporte, RabbitMQ y las rutas de los archivos.
3. `ContextoSede.Crear(opciones)` arma la sede. Si falla (por ejemplo, la sede no está en `sedes.json`), muestra el error y termina.
4. Si no se pasó `--urls`, escucha en el puerto de la sede según `sedes.json`, en `0.0.0.0` (todas las interfaces de red), para que otra computadora pueda conectarse.
5. Registra el contexto como **singleton** (una sola instancia para todos los controladores), los controladores y los archivos estáticos de `wwwroot`.
6. `ApplicationStarted` → `contexto.AlIniciar()`: anuncia el inicio a las demás sedes. Se hace aquí y no antes porque el servidor **ya escucha** y puede recibir las respuestas.
7. `ApplicationStopping` → `contexto.AlCerrar()`: guarda y cierra la mensajería.

### 3.2 `OpcionesSede.cs`

Lee cada clave con un valor por defecto (`Sede`, `Transporte`, `RabbitMQ:Host/Usuario/Contrasena`, `Archivos:Datos/Ejemplos/Sedes/Rutas`, `TiempoEsperaMs`). Convierte rutas relativas como `../../data` en absolutas desde la carpeta del proyecto web.

### 3.3 `ContextoSede.cs` (el más importante de su parte)

`Crear(opciones)` en orden. **Fíjese de quién es cada pieza:**

| # | Qué hace | Código de |
|---|---|---|
| 1 | `ConfiguracionRed.CargarSedes(sedes.json)` y busca la sede de esta instancia | Kevin |
| 2 | `SemillaDatos.SembrarInventario`: copia el inventario de ejemplo la primera vez | Kevin |
| 3 | `AlmacenSede.CargarSede`, `AlmacenGlobal.Cargar` y actualiza en la copia global lo propio | Kevin |
| 4 | `Grafo.CargarDesdeJson(rutas.json)` + `RegistrarAlias` de cada sede; verifica que el vértice de esta sede exista | Felipe |
| 5 | `AlmacenRecorridos.Cargar` → `GestorRecorridos` | Kevin → Felipe |
| 6 | `CrearTransporte`: **RabbitMQ** (si no conecta, la sede sigue sola y `EstadoMensajeria` lo explica), **Http** (tabla hash con la URL de cada sede) o **Ninguno** | Felipe |
| 7 | `ProcesadorMensajes` + `CoordinadorReservasDistribuidas` + `Procesador.Iniciar()` | Felipe |
| 8 | `GestorPedidosDistribuidos` y conecta los eventos `EstadoCambiado` → `Guardar()` | Felipe → usted |

**Otros miembros:**
- `Guardar()`: dentro de `lock (Sede)` guarda los **5 JSON** (inventario, pedidos, ventas, global, recorridos).
- `AvisarCambioInventario(codigos)`: después de agregar unidades, vender o crear un producto; sincroniza con las demás sedes y guarda.
- `EstadoMensajeria`, `MensajeriaConectada`: los usa el encabezado de la página.
- `AlIniciar()` y `AlCerrar()`.

---

## 4. Dtos

| Archivo | Qué tiene |
|---|---|
| `SolicitudesApi.cs` | `PedidoSolicitud` (destino + productos), `UnidadesSolicitud` (código + cantidad), `ProductoNuevoSolicitud` |
| `RespuestasApi.cs` | Una clase por respuesta: `SedeInfoRespuesta` (con `Sedes[]`), `ItemInventarioRespuesta`, `PedidoRespuesta`, `ResultadoPedidoRespuesta`, `PlanRespuesta`… **Todas usan arreglos**, nunca `List<T>` |
| `Convertidor.cs` | Pasa de `ListaDinamica`, `Pedido`, `ResultadoPlanEntrega`… a esas respuestas. Por ejemplo, `Pedido(...)` agrega el nombre de cada producto (lo busca en el catálogo global) y el estado como texto; `Rendimiento(...)` marca "Sin traslado" cuando el tiempo es 0 |

`System.Text.Json` convierte las propiedades a **camelCase**, así que en JavaScript se leen como `estado.sede.codigo`, `pedido.montoTotal`, etc.

---

## 5. Controladores y API REST

**`ControladorBase`:** todos heredan de él.
- `Contexto`: el `ContextoSede`, que llega por inyección de dependencias.
- `Error(mensaje)`: un **400** con `{ "mensaje": "…" }`, sin el "(Parameter 'x')" que agrega .NET.
- Las lecturas se hacen dentro de `lock (Contexto.Sede)`, para que el hilo de mensajes no cambie los datos a mitad de una respuesta.

| Controlador | Método y ruta | Qué llama |
|---|---|---|
| `SedeController` | GET `/api/sede` | Configuración, estado de la mensajería, `ProximaSalida`, lista de sedes |
| `InventarioController` | GET `/api/inventario` | `InventarioLocal.ListarOrdenado` |
| | GET `/api/inventario/{codigo}` | `Consultar` (404 si no existe) |
| | POST `/api/inventario/unidades` | `AgregarUnidades` + `AvisarCambioInventario` |
| | POST `/api/inventario/productos` | Valida código, nombre, precio > 0 y cantidad ≥ 0; `RegistrarProducto` |
| | POST `/api/inventario/ventas` | `SedeLocal.VenderDirecto` |
| `CatalogoController` | GET `/api/catalogo` | `InventarioGlobal.ListarCatalogo` |
| `PedidosController` | GET `/api/pedidos`, GET `/api/pedidos/pendientes` | `GestorPedidos` |
| | POST `/api/pedidos` | `GestorPedidosDistribuidos.RealizarPedido`. **Siempre 200** con `aceptado` y el mensaje (un pedido rechazado no es un error del servidor) |
| `VentasController` | GET `/api/ventas` | `RegistroVentas` + `TotalIngresos` |
| `EstadisticasController` | GET `/api/estadisticas/estrella`, GET `/api/estadisticas/peores?cantidad=5` | `Estadisticas` |
| `RutasController` | GET `/api/rutas/grafo`, `/destinos`, `/camino?destino=X&origen=Y` | `Grafo` y `Dijkstra` |
| `EntregasController` | GET `/api/entregas`, `/plan`, `/recorridos`; POST `/iniciar`, `/entregar`, `/finalizar` | `GestorRecorridos`, y luego `Guardar()` |
| `MensajesController` | POST `/api/mensajes` | `TransporteHttp.Recibir` (solo en modo HTTP; si no, 503) |

En total son **23 endpoints**. Para probar los GET, ábralos directamente en el navegador.

---

## 6. La página web

**Reglas que cumple:** HTML + CSS + JavaScript **sin frameworks** ni compilación; en JS, **sin funciones flecha ni ternarios** (funciones con nombre); máximo 2 fuentes.

### 6.1 `index.html`

- **Íconos SVG** al inicio del `<body>`: un `<svg style="display:none">` con `<symbol id="icono-tienda">`, camión, reproducir, detener, reloj y buscar. Se usan con `<svg class="icono"><use href="#icono-camion"></use></svg>` y toman el color del texto (`currentColor`).
- **Encabezado** `header.rotulo`: logo, `#tituloSede`, `#ubicacionSede`, la insignia `#estadoMensajeria` (texto en `#textoMensajeria`), `#proximaSalida` y el `#toldo`.
- **Pestañas:** cada botón tiene `data-seccion="seccionX"`.
- **7 secciones** `<section class="seccion">`. Cada una empieza con `cabecera-seccion` (título + explicación). Las ocultas llevan la clase `oculto`.
- Al final carga `js/grafo.js` y `js/app.js` (en ese orden, porque `app.js` usa funciones de `grafo.js`).

### 6.2 `css/estilos.css`: 13 secciones numeradas

| # | Sección | Qué contiene |
|---|---|---|
| 1 | Variables comunes | Fuentes, grises, colores de estado, `--color-LIB/ALA/SJO/LIM` (toldo), medidas, tema gris por defecto |
| 2 | **Temas por sede** | `body.sede-LIB { … }` etc.: 5 variables cada uno |
| 3 | Base | `body`, títulos, `.oculto`, `.num`, `.icono`, foco del teclado |
| 4 | Encabezado y toldo | `.rotulo`, `.logo`, `.insignia`, `.toldo a.actual` |
| 5 | Pestañas | `.pestana.activa` |
| 6 | Títulos y bloques | `.cabecera-seccion`, `.bloque` (sin tarjeta), `.rejilla-principal` (3fr / 2fr) |
| 7 | Paneles | `.panel`, `.panel-destacado` (borde grueso), `.panel-columnas` |
| 8 | Formularios y botones | `.boton-principal`, `.boton-grande`, `.filtro.activo` |
| 9 | Tablas y estados | `.tabla`, `.estado-Pendiente/Entregado/Cancelado`, `.aviso`, `.vacio` |
| 10 | Comprobante | `.comprobante` (tiquete con borde punteado) |
| 11 | Entregas | `.datos`, `.simulacion`, `.barra`, `.siguiente-parada`, `.camino`, **clases del grafo** |
| 12 | Estadísticas | `.cifra-grande`, `.estrella` |
| 13 | Pantallas pequeñas | `@media (max-width: 960px)` y `600px` |

**Las 5 variables de cada tema:**

| Variable | Para qué | Liberia | Alajuela | San José | Limón |
|---|---|---|---|---|---|
| `--principal` | Rótulo, botones, ruta del grafo (con texto blanco) | `#A63D1C` | `#2E6B2F` | `#1D3A5F` | `#0E6B6B` |
| `--principal-oscuro` | Botón al pasar el mouse | `#7A2A12` | `#1F4D21` | `#12263F` | `#094C4C` |
| `--acento` | Logo, borde del comprobante | `#E8892B` | `#F2B705` | `#8C96A3` | `#F4C430` |
| `--fondo` | Fondo de la página | `#F5EEE6` | `#F4F3E6` | `#EDF0F3` | `#E9F2F0` |
| `--suave` | Pestaña activa, filas resaltadas, simulación | `#F7DFD2` | `#E3EFD9` | `#DCE5F0` | `#D3EDE8` |

**Cómo funciona el tema, en una frase:** todo el CSS usa `var(--principal)` y nunca escribe colores directamente; `cargarSede()` pone `class="sede-LIM"` en `<body>`, y la regla `body.sede-LIM` cambia las variables.

### 6.3 `js/app.js`: funciones por bloque

| Bloque | Función | Qué hace |
|---|---|---|
| Utilidades | `pedirJson(url, opciones)` / `enviarJson(url, cuerpo)` | `fetch` + JSON. Si la respuesta no es OK, lanza `Error` con el `mensaje` de la API |
| | `esc(valor)` | Escapa `< > & "` antes de meter texto en HTML (evita inyección) |
| | `colones(n)`, `fecha(iso)` | `₡1 250` y fecha de Costa Rica |
| | `mostrarAviso(texto, esExito)` / `ocultarAviso` | Aviso rojo o verde que se va a los 6 s |
| | `vacio(texto)`, `htmlCamino`, `htmlEstado`, `htmlDetalles` | Pedacitos de HTML reutilizables |
| | `llenarSelect(select, opciones)` | Llena un `<select>` **conservando la opción elegida** |
| Encabezado | `cargarSede()` | GET `/api/sede`: **pone `sede-XXX` en `<body>`**, nombre, insignia (el texto largo va en `title`), próxima salida y llama a `dibujarToldo` |
| | `dibujarToldo()` | Un `<a class="toldo-XXX">` por sede; la actual lleva `actual` |
| Pestañas | `cambiarPestana` / `activarPestana` / `cargarSeccion` | Muestran la sección, ponen el `#hash` en la URL y cargan sus datos |
| Pedido | `cargarFormularioPedido()` | Catálogo → productos; destinos con minutos o "(sin ruta)"; propone el más cercano |
| | `agregarLineaPedido` / `quitarLineaPedido` / `dibujarLineasPedido` | El "carrito" (`estado.lineasPedido`); suma los repetidos |
| | `realizarPedido()` / `htmlComprobante(pedido)` | POST `/api/pedidos` y arma el comprobante |
| Entregas | `cargarEntregas()` | GET `/api/entregas`, `/plan`, `/recorridos` (y `/rutas/grafo` la primera vez); habilita botones y llama a `dibujarGrafo` |
| | `iniciarRecorrido` / `entregarSiguiente` / `finalizarRecorrido` | POST y recargan |
| Simulación | `simularRecorrido()` | Inicia si hace falta; repite `animarTramo` + POST `/entregar` hasta terminar. **El cálculo sigue en el backend** |
| | `animarTramo(datos)` | Bucle con `esperar(50)`: minutos según `performance.now()`, `colocarVehiculo`, reloj (`horaSimulada`) y barra |
| | `esperar(ms)`, `minutosEntre`, `horaSimulada`, `dosDigitos`, `actualizarBotonesSimulacion`, `mostrarSimulacion`, `detenerSimulacion` | Auxiliares |
| Pedidos, Ventas, Inventario, Catálogo, Estadísticas | `cargarX` / `dibujarPedidos` / `cambiarFiltroPedidos` / `buscarPorCodigo` / `agregarUnidades` / `venderEnMostrador` / `registrarProducto` | Una tabla y sus formularios por pestaña |
| Inicio | `refrescarPeriodicamente()` | Cada 15 s: encabezado + pestañas de consulta |
| | `iniciar()` | Conecta todos los eventos, carga la sede y abre la pestaña del `#hash` |

**`esperar` sin función flecha** (pregunta típica):

```javascript
function esperar(milisegundos) {
  function ejecutor(resolver) {
    window.setTimeout(resolver, milisegundos);
  }
  return new Promise(ejecutor);
}
```

### 6.4 `js/grafo.js`

- `calcularPosiciones(vertices, aristas)`: **algoritmo de fuerzas**, porque `rutas.json` no trae coordenadas.
  - Todos los lugares se repelen.
  - Cada ruta es un resorte cuyo largo ideal crece con los minutos.
  - Una gravedad suave junta los componentes aislados.
  - Hace 700 iteraciones y se calcula **una sola vez**.
- `dibujarGrafo(contenedor, datos, marcas)`: crea el SVG. **No escribe colores**: pone clases (`arista`, `arista-camino`, `lugar-sede`, `lugar-destino`, `anillo-actual`), y el CSS (sección 11) da el color del tema.
- `aristaEnCamino`, `contiene`, `crearElementoSvg`: auxiliares.
- `puntoEnCamino(camino, tramos, minuto)`: interpola la posición según los minutos de cada arista.
- `colocarVehiculo`: un círculo del color de la sede + `<use href="#icono-camion">`.

---

## 7. Pruebas

**Usted responde por la suite completa:** `ConviTEC.Tests.csproj` referencia todos los proyectos, y las **164 pruebas** deben pasar antes de cada PR.

```powershell
dotnet test tests/ConviTEC.Tests
dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GrafoTests"   # una sola clase
```

| Grupo | Clases | Pruebas | Dueño del módulo |
|---|---|---|---|
| Estructuras | `EstructurasTests`, `EstructurasCasosTests`, `ListaDinamicaCasosTests` | 24 | Kevin |
| Lógica | `InventarioLocal`, `InventarioGlobal`, `GestorPedidos`, `SedeLocal`, `ModeloVentas`, `Estadisticas`, `AsignadorProveedores` | 63 | Kevin |
| Persistencia | `Persistencia`, `PersistenciaCasos`, `SemillaDatos`, `PersistenciaRecorridos` | 25 | Kevin |
| Grafo y entregas | `GrafoTests`, `PlanificadorEntregasTests`, `GestorRecorridosTests` | 33 | Felipe |
| Mensajería | `MensajeriaTests`, `GestorPedidosDistribuidosTests` | 19 | Felipe |

**Cómo se prueba algo distribuido sin RabbitMQ:** `SedeDePrueba` arma una sede completa conectada a un `BusMemoria` (`TransporteMemoria`). Con 2 o 3 de ellas en el mismo proceso se simula la red, y `Apagar()` simula una sede caída.

**Regla del curso:** sin lambdas. En vez de `Assert.Throws(() => …)` se usa `try/catch` con `bool lanzo`.

---

## 8. Script y documentación

### `scripts/iniciar_sedes.ps1`

| Opción | Para qué |
|---|---|
| `-Sedes LIB,ALA` | Qué sedes abrir (por defecto las 4) |
| `-IniciarRabbit` | Arranca RabbitMQ en Docker, espera a que esté listo y crea el usuario `convitec` |
| `-RabbitHost <IP>` | RabbitMQ en otra computadora |
| `-Transporte Http` | Sin broker |
| `-SinCompilar` | Abre sin compilar antes |

Abre una ventana por sede y muestra la IP de la computadora (para la computadora 2).

### Documentación

| Documento | Contenido |
|---|---|
| `README.md` | División, cómo funciona, requisitos, ejecutar, estructura, UML, ramas |
| `INSTRUCCIONES.md` | Todo en detalle: instalación, dos computadoras, uso, datos, pruebas, arquitectura, API, problemas |
| `COMO_EJECUTAR.md` | Guía rápida con lista para el día de la presentación |
| `docs/uml/` | 14 diagramas PlantUML (`.puml`) con PNG/SVG en `img/` |
| `docs/Documento_de_Diseno_ConviTEC.docx` | DI1–DI4: requerimientos con ID, 2 alternativas por decisión (AVL vs. categorías; RabbitMQ vs. HTTP) con comparativa ponderada, diseño y validación |
| `guias/` | 1: guía del cliente; 2: esta división; 3: guía técnica |

---

## 9. Ejercicios prácticos

Use una rama de práctica que **no va a subir**: `git switch -c practica-cris`. Al terminar, `git switch development` y `git branch -D practica-cris`.

- [ ] **Cambiar el color de una sede.** En `estilos.css` cambie `--principal` de Limón a `#5B2C83` y recargue http://127.0.0.1:5004. Explique por qué cambian el rótulo, los botones y la ruta del grafo a la vez. Deshágalo.
- [ ] **Ver la API cruda.** Abra `/api/sede`, `/api/catalogo` y `/api/entregas/plan` en el navegador y relacione cada campo con lo que muestra la página.
- [ ] **Error 400.** En la consola del navegador (F12) ejecute:
  ```javascript
  fetch("/api/inventario/unidades", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ codigoProducto: "XXX", cantidad: 1 }) }).then(function (r) { return r.json(); }).then(console.log)
  ```
  y vea el `{mensaje}`.
- [ ] **Punto de interrupción.** Ponga uno en `PedidosController` (POST) y siga un pedido entre sedes hasta `GestorPedidosDistribuidos`.
- [ ] **Sin RabbitMQ.** Arranque una sede con `--Transporte Ninguno` y vea la insignia roja y el texto del `title`.
- [ ] **Una prueba que falla.** En `GrafoTests` cambie un 65 por 66, corra y lea el mensaje de xUnit. Deshágalo.

---

## 10. Preguntas de defensa de su parte

**1. ¿Cómo se comunica la página con el backend?**
REST con `fetch` a `/api/...` de su **propia** sede. Las sedes entre sí **nunca** usan la API de la página: usan mensajes.

**2. ¿Qué hace `ContextoSede`?**
Arma la sede (sedes → datos → grafo → recorridos → transporte → gestores), mantiene todo en memoria y guarda los JSON después de cada cambio.

**3. ¿Por qué el contexto es singleton?**
Una sede = un solo estado en memoria. Todos los controladores y el hilo de mensajes deben ver los mismos objetos.

**4. ¿Cómo evitan que la API y los mensajes choquen?**
`lock (Contexto.Sede)` en cada lectura o escritura; es el mismo candado que usa el procesador de mensajes.

**5. ¿Por qué `POST /api/pedidos` responde 200 aunque se cancele el pedido?**
Porque la petición se procesó bien: el rechazo es un resultado de negocio (con su motivo), no un error del servidor.

**6. ¿Por qué arreglos en las respuestas y no listas?**
Regla del curso: sin colecciones nativas. `Convertidor` pasa de `ListaDinamica` a arreglos.

**7. ¿Cómo sabe cada página qué color usar?**
`cargarSede()` pide `/api/sede` y pone `sede-XXX` en `<body>`; el CSS cambia 5 variables. Es la misma página para las 4 sedes.

**8. ¿Cómo agregaría una sede nueva a la interfaz?**
Funciona sin cambios con un tema gris por defecto. Para darle color: un bloque `body.sede-XXX`, `--color-XXX` y `.toldo .toldo-XXX`.

**9. ¿Por qué sin frameworks?**
Para entender y explicar todo el código, sin compilación ni npm. Además, el curso prohíbe funciones flecha, y los frameworks las usan en todas partes.

**10. ¿Cómo dibujan el grafo si `rutas.json` no tiene coordenadas?**
Con un algoritmo de fuerzas: repulsión entre lugares, resortes en las rutas proporcionales a los minutos y gravedad hacia el centro.

**11. ¿La simulación calcula la ruta en JavaScript?**
No. El backend decide la siguiente parada con Dijkstra. El JS solo anima el camino que recibió (1 min = 1 s) y luego llama a `/api/entregas/entregar`, igual que el botón manual.

**12. ¿Cómo evitan inyección de HTML?**
`esc()` escapa los caracteres especiales antes de meter datos en `innerHTML`.

**13. ¿Qué es `esc` y por qué lo necesitan si los datos son suyos?**
Los nombres de productos los escribe un usuario (Producto nuevo); un `<script>` en un nombre se ejecutaría.

**14. ¿Cómo prueban la comunicación entre sedes sin RabbitMQ?**
`TransporteMemoria` + `BusMemoria`: varias sedes en el mismo proceso. Los mensajes se serializan a JSON igual que en la red.

**15. ¿Qué pasa si RabbitMQ no está al arrancar?**
`CrearTransporte` captura el error, la sede trabaja sola y la insignia lo muestra en rojo con el detalle.

**16. ¿Cómo se elige el puerto?**
De la URL de la sede en `sedes.json` (5001–5004), escuchando en `0.0.0.0`.

**17. ¿Por qué anunciar el inicio en `ApplicationStarted`?**
Porque el servidor ya escucha y puede recibir las respuestas de sincronización (sobre todo con HTTP).

**18. ¿Qué alternativas compararon en el documento de diseño?**
Catálogo: AVL vs. árbol por categorías (4,10 contra 3,20). Comunicación: RabbitMQ vs. HTTP directo (4,55 contra 3,45).

---

## 11. Lo que debe saber de las partes de los demás

### De Kevin (base)
- **AVL** por código: O(log n) garantizado; 4 casos de rotación. Se usa en el inventario local, el global y el producto estrella.
- **ListaDinamica** (duplica, O(1) amortizado), **TablaHash** (encadenamiento, ×31), **Pila**, **Cola** y **MergeSort** (O(n log n), estable).
- `Disponible = Cantidad − Reservada`. `ReservarDetalles` es todo o nada; `ConfirmarReserva` baja `Cantidad`.
- `AsignadorProveedores`: primero la sede local, luego las demás de mayor a menor disponible.
- Persistencia: DTO con `List<T>` solo ahí, escritura con `.tmp` y `InvalidDataException` si el JSON está dañado.

### De Felipe (distribuido)
- **Matriz de adyacencia** (0 = sin ruta, no dirigida). **Dijkstra con arreglos, O(V²)**. Infinito = inalcanzable (Guanacaste).
- Recorrido **voraz**: siguiente parada = destino pendiente más cercano. Agrupa pedidos del mismo lugar. Tiempo de traslado = minutos acumulados.
- 6 mensajes. RabbitMQ: exchange `convitec.sedes`, cola durable por sede, `BasicQos(1)`, `BasicNack` sin reencolar.
- **Dos fases** con espera de 8 s; cancela las respuestas tardías; `Cancelar` solo avisa a las que aceptaron.
- `RealizarPedido`: validar → asignar → reservar local → reservar remoto → Dijkstra → confirmar o cancelar todo.

---

## 12. Subir sus ramas y coordinar a los demás, paso a paso

Usted tiene **todos** los cambios pendientes en su computadora. El orden importa: siga los pasos tal cual.

### Paso 0. Revisar qué hay pendiente
```powershell
cd C:\Users\630206\Documents\ConviTEC-FAKE\KFC
git switch main
git pull
git status
```
Debe ver, entre otros:
- **Modificados:** `.gitignore`, `CAMBIOS_POR_RAMA.md`, `COMO_EJECUTAR.md`, `INSTRUCCIONES.md`, `docs/…`, los 4 archivos de `wwwroot/` y `.claude/settings.json`.
- **Sin seguimiento:** `guia_equipo/…`, `guias/…` y `.claude/skills/…`.

### Paso 1. Enviar a Kevin y Felipe sus archivos y sacarlos de su carpeta
- [ ] Cree **fuera del repositorio** (por ejemplo, en el Escritorio) dos carpetas: `para_kevin` y `para_felipe`.
- [ ] **Mueva** (no copie) a `para_kevin`, respetando las subcarpetas:
  ```
  guia_equipo/01_Estructuras.md
  guia_equipo/02_Modelo.md
  guia_equipo/03_Logica.md
  guia_equipo/04_Persistencia.md
  guias/2A_Persona_A_Kevin.md
  ```
- [ ] **Mueva** a `para_felipe`:
  ```
  guia_equipo/05_Grafo_y_Entregas.md
  guia_equipo/06_Mensajeria.md
  guias/2B_Persona_B_Felipe.md
  ```
- [ ] Comprima cada carpeta y envíela por WhatsApp, Drive o correo, con el enlace a su guía.
- [ ] `git status` ya **no** debe mostrar esos 8 archivos.

> **Por qué moverlos:** cuando la rama de Kevin o Felipe llegue a `development`, Git no le dejará hacer `git pull` si tiene en su carpeta archivos sin seguimiento con el mismo nombre.

### Paso 2. Crear `development`
```powershell
git switch -c development
git push -u origin development
```
- [ ] En GitHub (**Branches**) debe aparecer `development`.
- [ ] (Recomendado) En **Settings → Branches → Add rule** para `main`: marque **Require a pull request before merging**.
- [ ] Avise a Kevin y Felipe que ya pueden empezar.

> Sus cambios sin commit "viajan" con usted al cambiar de rama. No se pierden.

### Paso 3. Rama `feature/c-frontend-temas` (4 commits)
```powershell
git switch -c feature/c-frontend-temas

git add src/ConviTEC.Web/wwwroot/css/estilos.css
git commit -m "Frontend: hoja de estilos con variables y un tema de color por sede"

git add src/ConviTEC.Web/wwwroot/index.html
git commit -m "Frontend: encabezado tipo rótulo, toldo de sedes e íconos SVG"

git add src/ConviTEC.Web/wwwroot/js/app.js
git commit -m "Frontend: aplica el tema de la sede, toldo, comprobante y textos más claros"

git add src/ConviTEC.Web/wwwroot/js/grafo.js
git commit -m "Frontend: colores del grafo desde CSS y camión en SVG"

dotnet test tests/ConviTEC.Tests
git push -u origin feature/c-frontend-temas
```
- [ ] En GitHub: **Compare & pull request**, con **base `development`**.
- [ ] Título: `Rediseño de la interfaz con tema por sede`.
- [ ] Describa: temas por sede, toldo, íconos SVG, comprobante, sin cambios en la API. Adjunte 2 capturas de `docs/capturas/`.
- [ ] **Reviewer:** Felipe. Cuando apruebe: **Merge** + **Delete branch**.

### Paso 4. Esperar las ramas de Felipe y Kevin
- [ ] Felipe: `feature/b-mensajes-http-y-guias` → PR → **usted lo revisa** (corra las pruebas en su rama: `git fetch` y `git switch feature/b-mensajes-http-y-guias`).
- [ ] Kevin: `feature/a-guias-estructuras-logica` → PR → **usted lo revisa**.
- [ ] Después de cada merge, en su computadora:
  ```powershell
  git switch development
  git pull
  ```
  Si Git se queja de "untracked working tree files would be overwritten", es que no movió algún archivo del paso 1: muévalo y repita.

### Paso 5. (Opcional, decídanlo en equipo) Sacar del repositorio los archivos privados
Estos archivos ya están en GitHub, pero eran de trabajo interno: `CAMBIOS_POR_RAMA.md`, `CLAUDE.md`, `instrucciones.txt`, `Division_de_trabajo_entre_3.txt`, `Proyecto 2 ConvitecPDF.md` y `.claude/settings.json`.
- [ ] Agregue al final de `.gitignore`:
  ```
  # Archivos de trabajo interno (no van al repositorio final)
  .claude/
  CLAUDE.md
  CAMBIOS_POR_RAMA.md
  instrucciones.txt
  Division_de_trabajo_entre_3.txt
  Proyecto 2 ConvitecPDF.md
  ```
- [ ] Y, ya dentro de la rama del paso 6, quítelos del seguimiento **sin borrarlos de su computadora**:
  ```powershell
  git rm --cached CAMBIOS_POR_RAMA.md CLAUDE.md instrucciones.txt Division_de_trabajo_entre_3.txt "Proyecto 2 ConvitecPDF.md" .claude/settings.json
  ```

  Ojo: siguen visibles en el **historial** de GitHub. Para borrarlos también de ahí haría falta reescribir el historial, y no vale la pena.

Si deciden **no** sacarlos: en los pasos siguientes simplemente **no** haga `git add` de esos archivos, y descarte sus cambios locales con `git restore .claude/settings.json CAMBIOS_POR_RAMA.md`.

### Paso 6. Rama `feature/c-docs-guias` (6 o más commits)
```powershell
git switch development
git pull
git switch -c feature/c-docs-guias

git add .gitignore
git commit -m "Repositorio: actualiza .gitignore"

git add INSTRUCCIONES.md COMO_EJECUTAR.md
git commit -m "Docs: instrucciones y guía de ejecución con la interfaz nueva"

git add docs/capturas docs/Documento_de_Diseno_ConviTEC.docx
git commit -m "Docs: capturas y documento de diseño con la interfaz nueva"

git add guia_equipo/00_LEEME.md guia_equipo/07_Web_API.md guia_equipo/08_Frontend.md guia_equipo/09_Pruebas.md
git commit -m "Docs: guía del equipo para la web, el frontend y las pruebas"

git add guia_equipo/10_Flujos_paso_a_paso.md guia_equipo/11_Preguntas_de_defensa.md
git commit -m "Docs: flujos paso a paso y preguntas de defensa"

git add guias/1_Guia_del_cliente.md
git commit -m "Docs: guía de uso para el personal de las tiendas"

git add guias/2_Division_de_trabajo.md guias/2C_Persona_C_Cris.md
git commit -m "Docs: división de trabajo y guía de estudio de la persona C"
```
- [ ] La guía técnica:
  ```powershell
  git add guias/3_Guia_tecnica.md
  git commit -m "Docs: guía técnica del proyecto"
  ```
- [ ] Si hizo el paso 5: `git commit -m "Repositorio: deja de versionar archivos de trabajo interno"` (con lo que dejó el `git rm --cached`).
- [ ] `git status` debe quedar limpio, o solo con lo que decidió **no** subir.
- [ ] Suba la rama:
  ```powershell
  git push -u origin feature/c-docs-guias
  ```
- [ ] PR con **base `development`**, título `Documentación y guías del equipo`. **Reviewer:** Kevin. Merge + Delete branch.

### Paso 7. PR final `development` → `main`
- [ ] Prepare el código y pruebe:
  ```powershell
  git switch development
  git pull
  dotnet test tests/ConviTEC.Tests
  ```
- [ ] Abra las 4 sedes y haga un pedido entre sedes.
- [ ] En GitHub: **New pull request**, con base **`main`** y compare **`development`**. Título: `Versión final de ConviTEC`.
- [ ] Descripción: la lista de las 4 ramas con un enlace a cada PR.
- [ ] Pida la aprobación de **Kevin y Felipe**. Luego **Merge pull request**.
- [ ] (Opcional) `git switch main`, `git pull`, `git tag v1.0` y `git push origin v1.0`.

### Si algo sale mal

| Problema | Solución |
|---|---|
| Hice commit de un archivo que no debía | Si aún no hizo push: `git reset --soft HEAD~1`, quite el archivo con `git restore --staged <archivo>` y vuelva a hacer el commit |
| "untracked working tree files would be overwritten" al hacer pull | Mueva fuera del repositorio los archivos que nombra (paso 1) |
| El PR apunta a `main` | **Edit** junto al título → cambie la base a `development` |
| Conflicto en un PR | No debería pasar (las ramas tocan archivos distintos). Si pasa: `git switch <su rama>`, `git merge development`, resuelva en VS Code, commit y push |
| Se me pierden cambios al cambiar de rama | `git stash list`. Antes de cambiar de rama con cambios a medias puede hacer `git stash` y luego `git stash pop` |

---

## 13. Lista final

- [ ] Hice los 16 pasos de la [ruta de estudio](#1-ruta-de-estudio-paso-a-paso).
- [ ] Explico `ContextoSede.Crear` paso por paso y de quién es cada pieza.
- [ ] Explico cómo cambia el color de una sede (variables + clase en `<body>`).
- [ ] Respondo las 18 preguntas de la [sección 10](#10-preguntas-de-defensa-de-su-parte).
- [ ] Sé lo básico de Kevin y Felipe ([sección 11](#11-lo-que-debe-saber-de-las-partes-de-los-demás)).
- [ ] `development` tiene las 4 ramas, y el PR final a `main` está unido.
- [ ] Las 164 pruebas pasan en `main`.
