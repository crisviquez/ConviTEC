# División de trabajo de ConviTEC

Guía general del equipo: quién hizo cada parte, qué debe saber cada uno y cómo se suben las ramas a GitHub. De aquí salen las tres guías individuales:

| Persona | Rol | Guía personal |
|---|---|---|
| **A: Kevin** | Estructuras de datos, modelo, lógica de una sede y persistencia | [2A_Persona_A_Kevin.md](2A_Persona_A_Kevin.md) |
| **B: Felipe** | Grafo, Dijkstra, recorridos de entrega y mensajería entre sedes | [2B_Persona_B_Felipe.md](2B_Persona_B_Felipe.md) |
| **C: Cris** | API REST, interfaz web, pruebas, scripts y documentación | [2C_Persona_C_Cris.md](2C_Persona_C_Cris.md) |

> **La defensa es individual.** Pueden preguntarle a cualquiera sobre cualquier parte. Cada guía personal tiene una sección "Lo que debe saber de las partes de los demás". No se la salte.

---

## Contenido

1. [Cómo usar estas guías](#1-cómo-usar-estas-guías)
2. [El sistema en una página](#2-el-sistema-en-una-página)
3. [Quién hizo cada archivo](#3-quién-hizo-cada-archivo)
4. [Cómo se conectan las tres partes](#4-cómo-se-conectan-las-tres-partes)
5. [Reglas del curso que los tres deben dominar](#5-reglas-del-curso-que-los-tres-deben-dominar)
6. [Lo que los tres deben saber sí o sí](#6-lo-que-los-tres-deben-saber-sí-o-sí)
7. [Plan de estudio del equipo](#7-plan-de-estudio-del-equipo)
8. [Plan de ramas y cómo subir todo a GitHub](#8-plan-de-ramas-y-cómo-subir-todo-a-github)
9. [Lista final antes de la defensa](#9-lista-final-antes-de-la-defensa)

---

## 1. Cómo usar estas guías

1. **Lea este archivo completo una vez.** Le da el mapa general.
2. **Abra su guía personal** y siga las secciones en orden. Cada una tiene pasos con casillas `[ ]` para ir marcando.
3. **Tenga el código abierto al lado** (VS Code). Las guías dicen qué archivo abrir y qué buscar.
4. **Corra las pruebas de su parte** cuando la guía lo pida. Ver una prueba pasar (o fallar a propósito) enseña más que leer.
5. **Haga las sesiones cruzadas** de la [sección 7](#7-plan-de-estudio-del-equipo): cada uno explica su parte a los otros dos.
6. **Suba su rama** siguiendo la [sección 8](#8-plan-de-ramas-y-cómo-subir-todo-a-github) y los pasos de su guía personal.

Material de apoyo que ya existe en el repositorio:

| Archivo | Para qué sirve |
|---|---|
| `guia_equipo/01` a `11` | Explicación archivo por archivo, flujos completos y preguntas de defensa con respuesta |
| `INSTRUCCIONES.md` | Instalación, uso, arquitectura, API REST y solución de problemas |
| `COMO_EJECUTAR.md` | Cómo levantar las 4 sedes en una o dos computadoras |
| `docs/uml/` | 14 diagramas UML |
| `docs/Documento_de_Diseno_ConviTEC.docx` | Documento de diseño (requerimientos, alternativas, diseño) |
| `guias/1_Guia_del_cliente.md` | Cómo se usa la aplicación desde la tienda |

---

## 2. El sistema en una página

**Qué es:** 4 sedes (Liberia, Alajuela, San José, Limón). Cada una es **un programa independiente** con su propia página web, sus propios archivos JSON y su propio inventario. **Solo se comunican por mensajes** (RabbitMQ o, como alternativa, HTTP).

**Qué hace:** pedidos entre sedes (si a una no le alcanza, otras aportan), entregas con un vehículo que sale a las 11:00 y 15:00 y elige la ruta con Dijkstra, inventario, ventas y estadísticas.

**Las capas** (cada flecha significa "usa a"):

```
                       ┌───────────────────────────────┐
                       │  ConviTEC.Web           (C)   │  API REST + página web
                       └──────┬─────────────────┬──────┘
                              │                 │
              ┌───────────────▼──────┐   ┌──────▼───────────────────┐
              │ ConviTEC.Mensajeria  │   │ ConviTEC.Persistencia (A)│  archivos JSON
              │ (B)  mensajes,       │   └──────┬───────────────────┘
              │ reservas, pedidos    │          │
              └──────┬───────────────┘          │
              ┌──────▼───────────────┐          │
              │ ConviTEC.Grado   (B) │          │
              │ grafo, Dijkstra,     │          │
              │ recorridos           │          │
              └──────┬───────────────┘          │
              ┌──────▼──────────────────────────▼──┐
              │ ConviTEC.Logica              (A)   │  reglas de una sede
              └──────┬─────────────────────────────┘
              ┌──────▼─────────────────────────────┐
              │ ConviTEC.Modelo              (A)   │  datos (Pedido, Venta…)
              └──────┬─────────────────────────────┘
              ┌──────▼─────────────────────────────┐
              │ ConviTEC.Estructuras         (A)   │  lista, pila, cola, hash, AVL, MergeSort
              └────────────────────────────────────┘
```

- **A (Kevin)** construyó **la base**: todo lo demás usa sus estructuras y su lógica.
- **B (Felipe)** construyó **lo distribuido**: rutas y comunicación entre sedes.
- **C (Cris)** construyó **lo visible**: la API que usa la página, la página misma, las pruebas y la documentación.

> **Dato curioso para la defensa:** la carpeta se llama `src/ConviTEC.Grafo`, pero el proyecto y el namespace se llaman `ConviTEC.Grado`. Si se renombrara a `Grafo`, chocaría con la clase `Grafo`.

---

## 3. Quién hizo cada archivo

Esta es la asignación "oficial" para la defensa. Cada persona responde por estos archivos.

### Persona A: Kevin

| Carpeta | Archivos |
|---|---|
| `src/ConviTEC.Estructuras/` | `ListaDinamica.cs`, `Pila.cs`, `Cola.cs`, `TablaHash.cs`, `EntradaHash.cs`, `ArbolAVL.cs`, `NodoAVL.cs`, `MergeSort.cs` |
| `src/ConviTEC.Modelo/` | `Producto.cs`, `Sede.cs`, `ItemInventario.cs`, `DetallePedido.cs`, `Pedido.cs`, `Venta.cs`, `ProductoGlobal.cs`, `IngresoProducto.cs`, `RendimientoPedido.cs`, `RecorridoEntrega.cs` |
| `src/ConviTEC.Logica/` | `SedeLocal.cs`, `InventarioLocal.cs`, `InventarioGlobal.cs`, `GestorPedidos.cs`, `RegistroVentas.cs`, `Estadisticas.cs`, `AsignadorProveedores.cs` |
| `src/ConviTEC.Persistencia/` | `ArchivoJson.cs`, `DtosPersistencia.cs`, `AlmacenSede.cs`, `AlmacenGlobal.cs`, `AlmacenRecorridos.cs`, `SemillaDatos.cs`, `ConfiguracionRed.cs` |
| `datos_ejemplo/` | `sedes.json`, `LIB/ALA/SJO/LIM/inventario.json` |
| `tests/ConviTEC.Tests/` | Pruebas de estructuras, inventarios, pedidos, ventas, estadísticas, asignador y persistencia (112 pruebas) + `UtilPruebas.cs` |

### Persona B: Felipe

| Carpeta | Archivos |
|---|---|
| `src/ConviTEC.Grafo/` (proyecto `ConviTEC.Grado`) | `Grafo.cs` (con `ResultadoDijkstra`), `PlanificadorEntregas.cs`, `GestorRecorridos.cs` |
| `src/ConviTEC.Mensajeria/` | `Mensajes.cs`, `ITransporteMensajes.cs`, `RabbitMqMensajero.cs`, `TransporteHttp.cs`, `TransporteMemoria.cs`, `ProcesadorMensajes.cs`, `CoordinadorReservasDistribuidas.cs`, `GestorPedidosDistribuidos.cs` |
| `datos_ejemplo/` | `rutas.json` (las 15 rutas del enunciado) |
| Raíz | `README_GRAFO_MENSAJERIA.md` |
| `tests/ConviTEC.Tests/` | `GrafoTests`, `PlanificadorEntregasTests`, `GestorRecorridosTests`, `MensajeriaTests`, `GestorPedidosDistribuidosTests` (52 pruebas) + `RedDePrueba.cs`, `SedeDePrueba.cs` |

### Persona C: Cris (todo lo de la web, la calidad y la documentación)

| Carpeta | Archivos |
|---|---|
| `src/ConviTEC.Web/` | `Program.cs`, `appsettings.json`, `ConviTEC.Web.csproj` |
| `src/ConviTEC.Web/Servicios/` | `OpcionesSede.cs`, `ContextoSede.cs` |
| `src/ConviTEC.Web/Dtos/` | `SolicitudesApi.cs`, `RespuestasApi.cs`, `Convertidor.cs` |
| `src/ConviTEC.Web/Controllers/` | `ControladorBase.cs` + 9 controladores (Sede, Inventario, Catalogo, Pedidos, Ventas, Estadisticas, Rutas, Entregas, Mensajes) |
| `src/ConviTEC.Web/wwwroot/` | `index.html`, `css/estilos.css`, `js/app.js`, `js/grafo.js` |
| `tests/` | `ConviTEC.Tests.csproj` (el proyecto de pruebas) y la responsabilidad de que **las 164 pruebas pasen** |
| Raíz | `ConviTEC.sln`, `README.md`, `INSTRUCCIONES.md`, `COMO_EJECUTAR.md` |
| `scripts/` | `iniciar_sedes.ps1` |
| `docs/` | `uml/` (14 diagramas), `capturas/`, `Documento_de_Diseno_ConviTEC.docx` |
| Guías | `guia_equipo/`, `guias/` |

> **Pruebas:** cada persona escribió las pruebas de su propio módulo. Cris armó el proyecto de pruebas, las corre completas y vigila que no se rompan. Las pruebas usan las reglas del curso: sin lambdas; para comprobar errores, `try/catch` con una variable `bool lanzo`.

---

## 4. Cómo se conectan las tres partes

Si entiende estos dos recorridos, entiende el proyecto. Cada paso dice **de quién es el código**.

### Recorrido 1: Liberia pide 6 leches y 25 cafés para Cañas

| # | Qué pasa | Archivo | Dueño |
|---|---|---|---|
| 1 | La persona pulsa **Enviar pedido**; `realizarPedido()` hace `POST /api/pedidos` | `wwwroot/js/app.js` | C |
| 2 | El controlador recibe el JSON, lo pasa a `ListaDinamica<DetallePedido>` y llama al gestor | `PedidosController.cs` | C |
| 3 | `RealizarPedido` valida que Cañas exista en el grafo | `GestorPedidosDistribuidos.cs` + `Grafo.cs` | B |
| 4 | Une productos repetidos, pone precios y crea el pedido `LIB-0001` | `AsignadorProveedores.cs`, `GestorPedidos.cs` | A |
| 5 | Decide quién aporta: café 20 de LIB + 5 de SJO; leche 6 de SJO (la que más tiene) | `AsignadorProveedores.Asignar` + `MergeSort` | A |
| 6 | Reserva los 20 cafés locales (todo o nada) | `SedeLocal.ReservarDetalles` → `InventarioLocal` (AVL) | A |
| 7 | Envía `SolicitarReserva` a SJO y espera hasta 8 s | `CoordinadorReservasDistribuidas` → `ProcesadorMensajes` → `RabbitMqMensajero` | B |
| 8 | En SJO: reserva y responde `RespuestaReserva(aceptada)` | `ProcesadorMensajes.Procesar` → `SedeLocal.ReservarDetalles` | B → A |
| 9 | Verifica con Dijkstra que se puede llegar a Cañas (65 min) | `Grafo.Dijkstra` → `ResultadoDijkstra.EsAlcanzable` | B |
| 10 | Confirma: baja el inventario local, el pedido queda **Pendiente**, y SJO confirma lo suyo | `SedeLocal.AceptarPedido`, `Coordinador.Confirmar` | A + B |
| 11 | Avisa a todas las sedes el nuevo disponible | `ProcesadorMensajes.SincronizarProductos` | B |
| 12 | Guarda los 5 JSON de la sede | `ContextoSede.Guardar` → `AlmacenSede`, `AlmacenGlobal`, `AlmacenRecorridos` | C → A |
| 13 | Convierte la respuesta a arreglos y la página muestra el comprobante | `Convertidor.cs`, `app.js htmlComprobante` | C |

**Si algo falla** (sin ruta, sin unidades, SJO no responde): se cancela **todo**, se liberan las reservas locales y remotas y el pedido queda **Cancelado** con su **Motivo**.

### Recorrido 2: salida de San José con pedidos a Heredia, Cartago (×2) y Turrialba

| # | Qué pasa | Archivo | Dueño |
|---|---|---|---|
| 1 | **Iniciar salida** → `POST /api/entregas/iniciar` | `app.js` → `EntregasController` | C |
| 2 | Crea el recorrido `SJO-R001` con salida 11:00 o 15:00 | `GestorRecorridos.IniciarRecorrido` → `RecorridoEntrega` | B (+ modelo de A) |
| 3 | **Entregar** → Dijkstra desde San José → Heredia (20 min) es lo más cercano | `PlanificadorEntregas.CalcularSiguienteParada` | B |
| 4 | Marca entregado y **registra las ventas** | `SedeLocal.EntregarPedido` → `GestorPedidos.MarcarEntregado` + `RegistroVentas` | A |
| 5 | Repite: Cartago (85 acumulados, 2 pedidos juntos) → Turrialba (145) → finaliza | `GestorRecorridos.EntregarSiguiente` | B |
| 6 | El mapa resalta el camino y el camión se mueve en la simulación | `grafo.js`, `app.js animarTramo` | C |
| 7 | Estadísticas: rendimiento = monto ÷ minutos acumulados, ordenado con MergeSort | `Estadisticas.PeoresPedidos` | A |

---

## 5. Reglas del curso que los tres deben dominar

Están en `instrucciones.txt` y se cumplen en **todo** el código. Si en la defensa le preguntan "¿por qué escribieron esto así?", la respuesta casi siempre es una de estas:

| Regla | En vez de… | Se escribe… |
|---|---|---|
| Sin colecciones nativas en la lógica | `List<T>`, `Dictionary`, `.Sort()` | `ListaDinamica`, `TablaHash`, `ArbolAVL`, `MergeSort` |
| Sin lambdas ni LINQ | `lista.Where(x => …)` | Un `for` normal |
| Sin `!` | `if (!encontrado)` | `if (encontrado == false)` |
| Sin ternarios | `a ? b : c` | `if / else` |
| Sin `?.` ni `??` | `x?.Nombre ?? ""` | `if (x != null)` |
| Sin `switch` de expresión ni pattern matching | `switch (tipo) { … }` | Cadena de `if / else if` |
| Siempre llaves | `if (x) return;` | `if (x) { return; }` |
| JS sin funciones flecha | `function(e) => …` | `function cambiarPestana(evento) { … }` |

**Excepciones permitidas** (pueden preguntarlas):
- **Arreglos nativos `T[]`:** son la base de `ListaDinamica` y de la matriz del grafo.
- **`List<T>` solo en los DTO de persistencia:** `System.Text.Json` los necesita para leer y escribir. Los datos pasan de inmediato a las estructuras propias.
- **Los DTO de la API y de los mensajes usan arreglos** (`DetalleMensaje[]`), no listas.

---

## 6. Lo que los tres deben saber sí o sí

Si solo le da tiempo de estudiar una cosa, que sean estas 15. Las respuestas están en `guia_equipo/11_Preguntas_de_defensa.md`.

1. **Por qué un AVL** para el catálogo y no un BST normal ni un árbol por categorías.
2. **Qué es O(log n)** y por qué el AVL lo garantiza (rotaciones).
3. **Matriz de adyacencia:** `matriz[i, j]` = minutos; `0` = no hay ruta.
4. **Dijkstra con arreglos, O(V²):** distancias, anteriores y visitados; busca el mínimo de forma lineal.
5. **Cómo se detecta Guanacaste aislado:** la distancia queda en infinito, así que `EsAlcanzable` devuelve false.
6. **El recorrido es voraz:** en cada paso va al destino más cercano y recalcula. No es la ruta óptima global, y así lo pide el enunciado.
7. **Reservar → confirmar o cancelar** (dos fases): por qué no se descuenta de una vez.
8. **Todo o nada:** `ReservarDetalles` libera lo reservado si falla un producto.
9. **Qué pasa si una sede no responde:** el tiempo de espera de 8 s, la cancelación y la cancelación de respuestas tardías.
10. **Inventario local vs. global:** el global es una **copia** que se actualiza por mensajes. Ninguna sede lee los archivos de otra.
11. **`lock (sedeLocal)`:** la API y el hilo de mensajes no tocan la sede al mismo tiempo.
12. **Persistencia:** JSON por sede, escritura segura con `.tmp` y reconstrucción de las estructuras al arrancar.
13. **Producto estrella** (AVL que acumula ingresos) y **peores pedidos** (monto ÷ minutos, con MergeSort).
14. **Por qué RabbitMQ** y no HTTP directo (colas durables), y por qué HTTP quedó como alternativa.
15. **Sin nombres de ciudades en el código:** todo sale de `sedes.json` y `rutas.json`; los nombres se reconocen con o sin tilde.

---

## 7. Plan de estudio del equipo

Pensado para **una semana**. Ajústenlo a su calendario.

| Día | Cada uno por su lado | Juntos (30–45 min) |
|---|---|---|
| 1 | Leer este archivo y la sección 1 de su guía personal. Correr el programa con las 4 sedes (`COMO_EJECUTAR.md`) | Hacer un pedido entre sedes y una salida completa en la página, mirando el código de cada paso del [recorrido 1](#recorrido-1-liberia-pide-6-leches-y-25-cafés-para-cañas) |
| 2 | Su guía: archivos y funciones (primera mitad) | — |
| 3 | Su guía: archivos y funciones (segunda mitad) + correr sus pruebas | **Sesión cruzada 1: Kevin explica** estructuras, AVL, inventario y persistencia |
| 4 | Su guía: "Lo que debe saber de las partes de los demás" | **Sesión cruzada 2: Felipe explica** Dijkstra, recorridos y el protocolo de reservas |
| 5 | Subir su rama (sección 8 + su guía) | **Sesión cruzada 3: Cris explica** API, página, temas por sede y pruebas |
| 6 | Preguntas de defensa: responder en voz alta sin mirar | Simulacro: cada uno le hace 10 preguntas al azar a otro |
| 7 | Repasar lo que falló en el simulacro | Ensayo de la demostración (`INSTRUCCIONES.md`, "Demostración sugerida") |

**Regla de las sesiones cruzadas:** quien explica, explica **con el código abierto** y **sin leer la guía**. Los otros dos preguntan "¿y por qué?" al menos 3 veces.

---

## 8. Plan de ramas y cómo subir todo a GitHub

### 8.1 Cómo está el repositorio hoy

Repositorio: **https://github.com/crisviquez/KFC**

- **Todo el código ya está en `main`.** Cris subió el proyecto completo con el commit "todo" (121 archivos).
- **No existen** las ramas `development` ni `feature/...` que pide el curso.
- **Commits por persona hasta hoy:** Felipe 16, Cris 17 (con dos nombres de usuario, `Crisviquez` y `crisviquez`) y Kevin 6.
- **En la computadora de Cris falta subir:**
  - el rediseño de la interfaz;
  - la documentación actualizada (capturas y documento de diseño);
  - `guia_equipo/` y `guias/`.

Por eso **no se van a volver a subir los archivos de código que ya están**. Cada persona sube en su rama **lo que todavía falta** y que le corresponde. Así hay ramas, Pull Requests y commits reales de cada uno.

### 8.2 Las ramas

```
main ─────────────────────────────────────────────────────●  (versión final)
  │                                                       ▲
  └── development ──●─────────●─────────●─────────●───────┘  PR final
                    ▲         ▲         ▲         ▲
                    │         │         │         │
   feature/c-frontend-temas   │         │         │    (Cris)
          feature/b-mensajes-http-y-guias         │    (Felipe)
                    feature/a-guias-estructuras-logica (Kevin)
                                        feature/c-docs-guias (Cris)
```

| Orden | Rama | Persona | Qué sube | Commits |
|---|---|---|---|---|
| 0 | `development` | Cris | Nada nuevo: se crea a partir de `main` | — |
| 1 | `feature/c-frontend-temas` | Cris | Rediseño: `index.html`, `estilos.css`, `app.js`, `grafo.js` | 4 |
| 2 | `feature/b-mensajes-http-y-guias` | Felipe | Corrección del mensaje de error de `TransporteHttp.cs` + `guia_equipo/05`, `06` + su guía personal | 4 |
| 3 | `feature/a-guias-estructuras-logica` | Kevin | `guia_equipo/01`, `02`, `03`, `04` + su guía personal | 5 |
| 4 | `feature/c-docs-guias` | Cris | Documentación actualizada, capturas, documento de diseño, `guia_equipo/00, 07–11`, `guias/` | 6+ |
| 5 | PR `development` → `main` | Cris (los tres aprueban) | Todo junto | — |

**Por qué en este orden:**
- Los archivos de cada rama no se repiten entre ramas, así que **no habrá conflictos**.
- La rama de documentación va de última porque `guia_equipo/00_LEEME.md` y este archivo enlazan los archivos que suben Kevin y Felipe.

### 8.3 Reglas para todos

1. **Nunca suba directo a `main`.** Todo pasa por `development` con un Pull Request (PR).
2. **El PR siempre va hacia `development`.** GitHub propone `main` por defecto: **cámbielo** en el menú "base".
3. **Un commit = un cambio con sentido**, con un mensaje claro en español. Ejemplo: `Docs: guía de la lógica de una sede`.
4. **Otro miembro revisa y aprueba el PR** antes de unirlo: Cris revisa el de Kevin, Kevin el de Felipe y Felipe los de Cris.
5. **Antes de subir código, corra las pruebas:** `dotnet test tests/ConviTEC.Tests` (deben pasar las 164).
6. **Use su propia cuenta de GitHub** en su propia computadora, para que los commits salgan a su nombre.

### 8.4 Qué no se sube (o se saca)

| Archivo | Situación | Qué hacer |
|---|---|---|
| `data/` | Ya está ignorado | Nada |
| `.claude/` | `settings.json` **ya está subido** | No lo agregue a ningún commit. Cris decide si lo saca (paso opcional en su guía) |
| `CAMBIOS_POR_RAMA.md`, `CLAUDE.md`, `instrucciones.txt`, `Division_de_trabajo_entre_3.txt`, `Proyecto 2 ConvitecPDF.md` | **Ya están subidos**, aunque eran archivos de trabajo | Decisión del equipo. La guía de Cris explica cómo sacarlos del repositorio (siguen en el historial) |

### 8.5 Cómo llegan los archivos a Kevin y Felipe

Las guías nuevas y la corrección de Felipe se prepararon en la computadora de Cris. Para que **Kevin y Felipe los suban con su propia cuenta**:

1. **Cris** comprime y envía a cada uno sus archivos (WhatsApp, Drive o correo):
   - **A Kevin:** `guia_equipo/01_Estructuras.md`, `02_Modelo.md`, `03_Logica.md`, `04_Persistencia.md` y `guias/2A_Persona_A_Kevin.md`.
   - **A Felipe:** `guia_equipo/05_Grafo_y_Entregas.md`, `06_Mensajeria.md` y `guias/2B_Persona_B_Felipe.md`. La corrección de `TransporteHttp.cs` la hace Felipe a mano, con los pasos de su guía.
2. **Cris borra esas copias de su computadora** después de enviarlas (paso 1 de su guía). Si no lo hace, Git no lo dejará actualizar `development` cuando lleguen las versiones de Kevin y Felipe.
3. **Kevin y Felipe** siguen la sección "Subir mi rama" de su guía.

### 8.6 Pull Request final a `main`

Cuando las 4 ramas estén unidas en `development`:

1. Cris corre `dotnet test tests/ConviTEC.Tests` y abre las 4 sedes para probar.
2. En GitHub: **Pull requests → New pull request**, con base `main` y compare `development`.
3. Título: `Versión final de ConviTEC`. En la descripción, la lista de las 4 ramas.
4. **Los tres** revisan y Cris lo une con **Merge pull request**.
5. (Opcional) Marcar la versión: `git tag v1.0` y `git push origin v1.0`.

---

## 9. Lista final antes de la defensa

**Cada uno:**
- [ ] Terminé mi guía personal y marqué todas las casillas.
- [ ] Puedo explicar **sin mirar** los 13 pasos del [recorrido 1](#recorrido-1-liberia-pide-6-leches-y-25-cafés-para-cañas).
- [ ] Respondo en voz alta las 15 preguntas de la [sección 6](#6-lo-que-los-tres-deben-saber-sí-o-sí).
- [ ] Mi rama está unida a `development` y tengo al menos 5 commits a mi nombre en GitHub.
- [ ] Sé correr el programa (`COMO_EJECUTAR.md`) y las pruebas.

**El equipo:**
- [ ] Hicimos las 3 sesiones cruzadas y un simulacro de preguntas.
- [ ] `development` se unió a `main` y las 164 pruebas pasan.
- [ ] Probamos las 4 sedes en dos computadoras (o tenemos el plan B: las 4 en una sola).
- [ ] Borramos `data/` para empezar la demostración con datos limpios.
