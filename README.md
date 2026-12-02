# ConviTEC

Proyecto 2 de CE1103 Algoritmos y Estructuras de Datos 1: inventario distribuido y sistema de pedidos entre sedes de una cadena de tiendas de conveniencia.

**Contenido**

1. [Cómo funciona](#cómo-funciona)
2. [División de trabajo](#división-de-trabajo)
3. [Requisitos](#requisitos)
4. [Instalación](#instalación)
5. [Ejecutar en una computadora](#ejecutar-en-una-computadora)
6. [Ejecutar en dos computadoras](#ejecutar-en-dos-computadoras)
7. [Uso de la página de cada sede](#uso-de-la-página-de-cada-sede)
8. [Datos y configuración](#datos-y-configuración)
9. [Pruebas](#pruebas)
10. [Cómo está construido](#cómo-está-construido)
11. [API REST](#api-rest)
12. [Estructura del repositorio](#estructura-del-repositorio)
13. [Diagramas UML](#diagramas-uml)
14. [Problemas comunes](#problemas-comunes)
15. [Ramas](#ramas)

---

## Cómo funciona

- Hay **cuatro sedes** (Liberia, Alajuela, San José y Limón). Cada una es **una instancia independiente** del programa con su propio backend, su propia página web y sus propios archivos en `data/<SEDE>/`.
- Cada sede guarda su **inventario local en un árbol AVL** (búsqueda por código en O(log n)). También guarda una **copia del inventario global**, que se actualiza con los mensajes que envían las demás sedes.
- Las sedes **solo se comunican por mensajes** (RabbitMQ, o HTTP como alternativa sin broker). Ninguna sede lee los archivos ni las estructuras de otra: si necesita algo, se lo pide por mensaje y es la otra sede la que modifica su propio inventario.
- **Realizar un pedido**:
  1. Se validan los productos, las cantidades y el destino.
  2. Se decide qué sede aporta cada producto: primero la sede local y, si no alcanza, las otras.
  3. Se reserva en la sede local y se piden reservas a las demás por mensajes.
  4. Se verifica con **Dijkstra** que exista una ruta hasta el destino.
  5. Si todo está bien, se confirma: los inventarios bajan y el pedido queda pendiente de entrega. Si algo falla (no hay unidades, una sede no responde o no hay ruta), **se cancela el pedido completo, se liberan todas las reservas** y se muestra el motivo.
- **Entregas**: cada sede tiene dos salidas diarias (11:00 y 15:00). El vehículo sale de la sede. En cada paso, Dijkstra calcula el destino pendiente más cercano desde la ubicación actual. Se entregan todos los pedidos de ese destino (con eso se registran las ventas), el vehículo se mueve ahí y se vuelve a calcular. Al terminar se registra el tiempo total del recorrido.
- **Guanacaste** (Liberia–Cañas) es un componente aislado del grafo. Liberia puede pedir productos a otras sedes, pero solo entrega en Cañas o en Liberia.
- **Estadísticas**:
  - Producto estrella: el que más ingresos generó (unidades × precio).
  - Peores pedidos: los de menor rendimiento, calculado como monto ÷ minutos de traslado. Se ordenan con MergeSort propio.
- Todo se guarda en JSON después de cada operación. Al reiniciar, las estructuras se reconstruyen desde los archivos.

## División de trabajo

| Persona | Responsabilidad | Módulos principales |
|---|---|---|
| **A** (Kevin) | Estructuras de datos y lógica local | `ConviTEC.Estructuras` (lista, pila, cola, tabla hash, AVL, MergeSort), `ConviTEC.Modelo`, `ConviTEC.Logica` (inventario, pedidos, ventas, estadísticas), `ConviTEC.Persistencia` (archivos JSON) |
| **B** (Felipe) | Grafo, rutas y mensajería | `ConviTEC.Grado` (matriz de adyacencia, Dijkstra, planificador y recorridos de entrega), `ConviTEC.Mensajeria` (RabbitMQ, mensajes, protocolo de reservas entre sedes) |
| **C** (Cris) | API REST, frontend, pruebas y documentación | `ConviTEC.Web` (controladores REST y la interfaz en `wwwroot`), `tests/ConviTEC.Tests`, scripts, UML y README |

Todos los integrantes deben poder explicar el sistema completo, porque la defensa es individual.

## Requisitos

| Programa | Para qué | Cómo comprobarlo |
|---|---|---|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (el *SDK*, no solo el runtime) | Compilar y ejecutar | `dotnet --list-sdks` |
| [Git](https://git-scm.com/download/win) | Descargar el proyecto | `git --version` |
| Un navegador (Chrome, Edge o Firefox) | Abrir la página de cada sede | — |
| [Docker Desktop](https://www.docker.com/products/docker-desktop) | Levantar RabbitMQ. Solo hace falta en la computadora que tenga el broker; sin Docker se puede usar el modo HTTP | `docker --version` |

Si solo tiene un runtime más nuevo (por ejemplo .NET 10), defina antes de ejecutar `$env:DOTNET_ROLL_FORWARD = "Major"` en PowerShell (o `export DOTNET_ROLL_FORWARD=Major` en bash). El script de inicio ya lo hace por usted.

## Instalación

Todos los comandos se ejecutan en **PowerShell**, dentro de la carpeta del proyecto (donde está `ConviTEC.sln`).

1. Descargue el proyecto y compílelo:

       git clone https://github.com/crisviquez/ConviTEC.git
       cd ConviTEC
       dotnet build ConviTEC.sln

   Debe terminar con `Build succeeded`. La primera vez se descargan los paquetes de RabbitMQ y xUnit, así que se necesita internet.

2. **Solo si va a usar RabbitMQ:** abra Docker Desktop, espere a que diga *Engine running* y cree el contenedor una única vez:

       docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

   Para comprobarlo, abra http://localhost:15672 (usuario `guest`, contraseña `guest`). Otro día basta con `docker start rabbitmq`. El script de inicio también puede crearlo y encenderlo con la opción `-IniciarRabbit`.

Si el proyecto ya estaba descargado, actualícelo con `git pull`. Si se queja de `datos_ejemplo/sedes.json`, descarte el cambio local con `git checkout -- datos_ejemplo/sedes.json` y vuelva a intentarlo.

## Ejecutar en una computadora

Cada sede es un programa aparte, con su propio puerto:

| Sede | Código | Dirección |
|---|---|---|
| Liberia | `LIB` | http://127.0.0.1:5001 |
| Alajuela | `ALA` | http://127.0.0.1:5002 |
| San José | `SJO` | http://127.0.0.1:5003 |
| Limón | `LIM` | http://127.0.0.1:5004 |

**Con RabbitMQ** (la opción del enunciado). Con Docker Desktop abierto:

    powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -IniciarRabbit

Se abren **cuatro ventanas**, una por sede. Cuando cada una diga `Abra en el navegador: ...`, abra las direcciones de la tabla (lo más cómodo es una pestaña por sede).

**Sin Docker** (las sedes se envían los mensajes directamente por HTTP):

    powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Transporte Http

**Una sede a mano**, sin el script:

    dotnet run --project src/ConviTEC.Web -- --Sede LIB
    dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Http

Si RabbitMQ no está disponible al iniciar, la sede sigue funcionando sola con su inventario local y el encabezado de la página lo indica en rojo.

### Opciones del script `iniciar_sedes.ps1`

| Opción | Para qué | Ejemplo |
|---|---|---|
| `-Sedes` | Qué sedes abrir (por defecto, las 4) | `-Sedes LIB,ALA` |
| `-IniciarRabbit` | Arranca RabbitMQ en Docker (lo crea si no existe), espera a que esté listo y crea el usuario `convitec` | `-IniciarRabbit` |
| `-RabbitHost` | IP de la computadora con RabbitMQ (por defecto, `localhost`) | `-RabbitHost 192.168.10.149` |
| `-Transporte` | `RabbitMQ` (por defecto) o `Http` | `-Transporte Http` |
| `-RabbitUsuario` / `-RabbitContrasena` | Otro usuario de RabbitMQ (por defecto, `guest` en local y `convitec` en remoto) | `-RabbitUsuario otro -RabbitContrasena clave` |
| `-SinCompilar` | Abre las sedes sin compilar antes (más rápido si no hubo cambios) | `-SinCompilar` |

### Cerrar y reiniciar

| Quiero… | Hago… |
|---|---|
| Cerrar las sedes | Cierre sus ventanas o presione `Ctrl + C`. Los datos ya se guardan después de cada operación |
| Cerrar procesos que quedaron abiertos | `Stop-Process -Name ConviTEC.Web -Force` |
| Apagar RabbitMQ | `docker stop rabbitmq` |
| Empezar con los datos iniciales | Cierre las sedes y borre la carpeta `data/` (o solo `data/LIB/`, por ejemplo) |

## Ejecutar en dos computadoras

Ejemplo: la **computadora 1** tiene RabbitMQ y las sedes LIB y ALA, y la **computadora 2** tiene SJO y LIM. Las dos deben estar en **la misma red** (el mismo Wi-Fi o el mismo hotspot).

**Preparación (una sola vez):**

1. En ambas computadoras, siga los pasos de [Instalación](#instalación). La computadora 2 no necesita Docker.
2. En la computadora 1, abra el firewall con PowerShell **como administrador**:

       New-NetFirewallRule -DisplayName "ConviTEC" -Direction Inbound -Protocol TCP -LocalPort 5672,15672,5001-5004 -Action Allow -Profile Any

   `-Profile Any` hace que la regla también funcione en redes "Públicas", como el hotspot de un celular.

**Cada vez que se inicia:**

1. **Computadora 1, siempre primero.** Apague cualquier VPN, abra Docker Desktop y ejecute:

       powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes LIB,ALA -IniciarRabbit

   El script arranca RabbitMQ, crea el usuario `convitec` (RabbitMQ no permite usar `guest` desde otra máquina), abre las sedes y al final **muestra la IP de la computadora**. Anótela.

2. **Computadora 2**, con la IP que anotó:

       powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes SJO,LIM -RabbitHost 192.168.10.149

   Si no logra llegar a RabbitMQ, el script se detiene con el mensaje "No se llega a ... en el puerto 5672" en lugar de abrir sedes desconectadas. Revise [Problemas comunes](#problemas-comunes).

**Comprobar que todo funciona:**

| Qué revisar | Qué debe verse |
|---|---|
| Encabezado de cada sede | Punto **verde** "Conectada con las otras sedes". Un punto rojo con "Sin conexión: trabaja sola" indica que esa sede está aislada (al pasar el mouse se ve el detalle) |
| Pestaña *Catálogo de la red* | Columnas LIB, ALA, SJO y LIM con cantidades |
| Panel de RabbitMQ: `http://<IP computadora 1>:15672` (usuario `convitec`, clave `convitec123`) | Colas `sede.LIB`, `sede.ALA`, `sede.SJO` y `sede.LIM` |
| Pedido de prueba: en LIB, pida leche con destino Cañas | Se acepta con "Sedes participantes: SJO…" y el inventario de SJO baja |

**Reglas importantes:**

- **Cada sede se abre en una sola computadora a la vez.** Si LIB se abre en dos, ambas leen de la misma cola y el inventario queda inconsistente. Sí se pueden repartir como quiera: 2 y 2, 3 y 1…
- **Los datos de una sede viven en la computadora donde se usó** (`data/<SEDE>/`). Si mueve una sede a otra computadora, empieza con el inventario de ejemplo.
- **La IP puede cambiar** al cambiar de red o al reconectarse al hotspot. Use siempre la que muestra el script de la computadora 1.
- **Con RabbitMQ no hay que editar `sedes.json`.** Solo se edita si usa `-Transporte Http` entre dos computadoras: en ese caso, ponga la IP real de cada sede en `datos_ejemplo/sedes.json` (igual en ambas computadoras) y abra los puertos 5001–5004 en las dos.
- Conecte las computadoras al **cargador**: el ahorro de batería puede cortar el Wi-Fi. Si la red falla, el plan B es abrir las cuatro sedes en una sola computadora.

## Uso de la página de cada sede

Todas las sedes tienen la misma estructura, pero cada una con **su propio tema de colores**: Liberia en terracota, Alajuela en verde hoja y amarillo mango, San José en azul profundo y Limón en turquesa y amarillo caribeño.

- **Encabezado:** nombre de la sede, estado de la mensajería (verde = conectada; rojo = trabaja sola) y la hora de la próxima salida del vehículo.
- **Franja de colores:** una sede por color; cada una es un enlace que abre la página de esa sede.
- Se puede abrir una pestaña directamente agregando `#pedido`, `#entregas`, `#pedidos`, `#ventas`, `#inventario`, `#catalogo` o `#estadisticas` a la dirección; por ejemplo, http://127.0.0.1:5003/#entregas.

| Pestaña | Qué se hace |
|---|---|
| **Hacer pedido** | Elegir el producto y la cantidad, presionar **Agregar** (si el producto se repite, se suman las cantidades), elegir dónde se entrega y presionar **Enviar pedido**. A la derecha aparece el **comprobante**: dice si se aceptó o por qué se rechazó, qué sedes aportaron y el total. Los destinos sin ruta aparecen marcados "(sin ruta desde esta sede)". |
| **Entregas** | **Iniciar salida** (11:00 o 15:00), **Entregar en la siguiente parada** (Dijkstra elige el destino más cercano y entrega todos sus pedidos) y **Terminar recorrido**. **Simular recorrido (1 min = 1 s)** hace todo el recorrido solo: el camión avanza por el mapa con un reloj simulado y una barra de progreso, y se puede detener en cualquier momento. Abajo se ven el mapa con el camino resaltado, la siguiente parada, los pedidos por entregar, el plan completo y los recorridos hechos. |
| **Pedidos** | Historial con filtros (Todos, Pendientes, Entregados, Cancelados) y el motivo de cada cancelación. |
| **Ventas** | Total de ingresos y cada venta con fecha, origen (pedido o mostrador), producto, cantidad, precio y monto. |
| **Inventario** | Recibir mercadería, vender en mostrador y agregar productos nuevos; tabla con existencias, reservadas y disponibles; búsqueda por código. |
| **Catálogo de la red** | Todos los productos de ConviTEC con lo disponible en cada sede. |
| **Estadísticas** | Producto estrella y los 5 pedidos de menor rendimiento. |

Las fuentes de la página vienen de Google Fonts. Sin internet se ve con Segoe UI o Arial y funciona igual.

### Recorrido de prueba

1. En **Liberia**, pida leche (solo existe en otras sedes) con destino **Cañas**: se acepta, y en *Catálogo de la red* de cualquier sede se ve que bajó la leche de San José.
2. En **Liberia**, pida cualquier producto con destino **Cartago**: se cancela con el motivo "no existe una ruta" y las reservas se liberan (en *Inventario*, reservadas = 0).
3. En **San José**, haga pedidos a Heredia, Cartago (dos) y Turrialba. En *Entregas* inicie la salida y entregue paso a paso: Heredia → Cartago → Turrialba, 145 minutos en total.
4. Revise *Ventas* y *Estadísticas*.
5. Cierre una sede y vuelva a abrirla: los datos siguen ahí.

## Datos y configuración

**Datos de cada sede (`data/<SEDE>/`).** Se crean solos al usar el programa y no se suben a Git. Si la carpeta de una sede no existe, su inventario inicial se copia de `datos_ejemplo/<SEDE>/inventario.json`.

| Archivo | Contenido |
|---|---|
| `inventario.json` | Productos de la sede con su cantidad y lo reservado |
| `pedidos.json` | Todos los pedidos (pendientes, entregados y cancelados) con su motivo |
| `ventas.json` | Ventas con fecha, precio, monto y pedido de origen |
| `inventario_global.json` | Última copia conocida de lo disponible en las otras sedes |
| `recorridos.json` | Salidas de entrega, incluida la que esté en curso |

**Red de sedes y rutas (`datos_ejemplo/`).** Si cambian las sedes o las rutas, solo se editan estos archivos; no hay que tocar el código.

- `sedes.json`: cada sede con su código, nombre, provincia, el lugar del mapa donde está y su dirección web.
- `rutas.json`: cada ruta con origen, destino, código y tiempo en minutos.
- El lugar de cada sede debe existir en `rutas.json`. Los nombres se pueden escribir con o sin tilde y sin importar mayúsculas (`Canas` y `Cañas` son el mismo lugar).
- Si agrega una sede nueva, cree también `datos_ejemplo/<CODIGO>/inventario.json`; si no, empieza vacía.

**Opciones de la aplicación.** Están en `src/ConviTEC.Web/appsettings.json` y cualquiera se puede cambiar al ejecutar con `-- --Clave valor`:

| Clave | Por defecto | Para qué |
|---|---|---|
| `Sede` | `SJO` | Qué sede levanta esta instancia |
| `Transporte` | `RabbitMQ` | `RabbitMQ`, `Http` o `Ninguno` (sin mensajería) |
| `RabbitMQ:Host` | `localhost` | IP del servidor RabbitMQ |
| `RabbitMQ:Usuario` / `RabbitMQ:Contrasena` | `guest` / `guest` | Credenciales del broker |
| `TiempoEsperaMs` | `8000` | Cuánto se espera la respuesta de las otras sedes al reservar |
| `Archivos:Datos` | `../../data` | Carpeta de datos (útil para probar con una carpeta aparte) |
| `urls` | según `sedes.json` | Forzar otra dirección o puerto, por ejemplo `--urls http://0.0.0.0:6000` |

## Pruebas

Desde la raíz del proyecto:

    dotnet test tests/ConviTEC.Tests

Deben pasar las **164 pruebas**. Para correr solo un grupo:

    dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GrafoTests"

| Grupo | Archivos |
|---|---|
| Estructuras | `EstructurasTests`, `EstructurasCasosTests`, `ListaDinamicaCasosTests` |
| Inventario, pedidos y ventas | `InventarioLocalTests`, `InventarioGlobalTests`, `GestorPedidosTests`, `SedeLocalTests`, `ModeloVentasTests`, `EstadisticasTests`, `AsignadorProveedoresTests` |
| Persistencia | `PersistenciaTests`, `PersistenciaCasosTests`, `SemillaDatosTests`, `PersistenciaRecorridosTests` |
| Grafo y entregas | `GrafoTests`, `PlanificadorEntregasTests`, `GestorRecorridosTests` |
| Comunicación entre sedes | `MensajeriaTests`, `GestorPedidosDistribuidosTests` |

Las pruebas de comunicación no necesitan RabbitMQ: usan un bus en memoria que simula varias sedes dentro del mismo programa.

## Cómo está construido

El sistema está dividido en capas. Cada capa solo usa a las que están debajo de ella, y la página web no tiene reglas de negocio: solo traduce lo que pide el usuario a llamadas de las capas de abajo.

    Web  →  Mensajería  →  Grafo  →  Lógica  →  Modelo  →  Estructuras
     └──→  Persistencia (archivos JSON) ──→  Lógica

**Estructuras de datos propias.** Siguiendo las reglas del curso, la lógica no usa `List<T>`, `Dictionary`, LINQ ni `Sort()`; usa estas estructuras hechas por el equipo:

| Estructura | Dónde se usa | Por qué |
|---|---|---|
| `ListaDinamica<T>` | Historiales, resultados, listas de sedes | Acceso por posición inmediato y crece sola |
| `ArbolAVL<T>` | Inventario local, catálogo global, ingresos por producto | Búsqueda rápida garantizada (O(log n)) y recorrido en orden |
| `TablaHash<T>` | Pedidos por id, nombres y alias del grafo | Búsqueda en tiempo constante en promedio |
| `Cola<T>` | Buzón de mensajes del transporte HTTP | Respeta el orden de llegada |
| `Pila<T>` | Reconstruir el camino de Dijkstra | Invierte el camino (de destino a origen) |
| `MergeSort` | Peores pedidos, orden de sedes proveedoras | Ordena en O(n log n) |

**Reservas.** En cada producto, lo disponible es la cantidad menos lo reservado. Una sede reserva **todo o nada**: si no puede apartar todo lo que se le pide, no aparta nada. Después, la reserva se confirma (se descuenta) o se cancela (se devuelve).

**Grafo y rutas.** El mapa se guarda en una matriz de adyacencia y las rutas más cortas se calculan con Dijkstra. Si un lugar queda a distancia infinita, no hay ruta: así se detecta que Guanacaste está aislado.

**Mensajes entre sedes.** Cada sede tiene su propia cola en RabbitMQ (`sede.LIB`, `sede.ALA`…) y entiende estos mensajes:

| Mensaje | Qué hace la sede que lo recibe |
|---|---|
| `SolicitarSincronizacion` | Envía su inventario completo a quien lo pidió (se usa al arrancar) |
| `SincronizarInventario` | Actualiza su copia del inventario global |
| `SolicitarReserva` | Intenta reservar todo lo pedido y responde |
| `RespuestaReserva` | Avisa si la reserva fue aceptada o rechazada, y por qué |
| `ConfirmarReserva` | Descuenta lo reservado |
| `CancelarReserva` | Libera lo reservado |

**Reserva en dos fases.** Para un pedido entre sedes, primero se pide reserva a cada sede proveedora y se esperan las respuestas (8 segundos por defecto). Si todas aceptan y hay ruta, se confirma en todas; si no, se cancela en las que habían aceptado. Si una aceptación llega tarde, se cancela automáticamente, para que nunca queden unidades apartadas por un pedido que ya no existe.

**Concurrencia.** La página y los mensajes que llegan de otras sedes pueden tocar la misma sede al mismo tiempo, así que todo cambio se hace con un bloqueo (`lock`): los pedidos de una sede se procesan de uno en uno.

**Guardado.** Después de cada cambio se escriben los JSON. Cada archivo se escribe primero en un archivo temporal y luego se reemplaza, para no dejarlo a medias si el programa se cierra de golpe.

## API REST

Cada sede expone su API en su propia dirección (por ejemplo `http://127.0.0.1:5001/api/...`). Es la misma que usa la página.

| Método | Ruta | Uso |
|---|---|---|
| GET | `/api/sede` | Datos de la sede, estado de la mensajería, próxima salida y sedes de la red |
| GET | `/api/inventario` | Inventario local ordenado por código |
| GET | `/api/inventario/{codigo}` | Buscar un producto |
| POST | `/api/inventario/unidades` | `{codigoProducto, cantidad}`: recibir mercadería |
| POST | `/api/inventario/productos` | `{codigo, nombre, descripcion, categoria, precio, cantidad}`: producto nuevo |
| POST | `/api/inventario/ventas` | `{codigoProducto, cantidad}`: venta en mostrador |
| GET | `/api/catalogo` | Catálogo global con lo disponible por sede |
| GET | `/api/pedidos` | Historial de pedidos |
| GET | `/api/pedidos/pendientes` | Pedidos pendientes |
| POST | `/api/pedidos` | `{destino, productos:[{codigoProducto, cantidad}]}`: realizar pedido |
| GET | `/api/ventas` | Historial de ventas e ingresos |
| GET | `/api/estadisticas/estrella` | Producto estrella |
| GET | `/api/estadisticas/peores?cantidad=5` | Peores pedidos |
| GET | `/api/rutas/grafo` | Lugares y rutas del mapa |
| GET | `/api/rutas/destinos` | Lugares y si son alcanzables desde la sede |
| GET | `/api/rutas/camino?destino=X&origen=Y` | Camino más corto |
| GET | `/api/entregas` | Ubicación del vehículo, recorrido en curso, siguiente parada y pendientes |
| GET | `/api/entregas/plan` | Plan completo desde la ubicación actual |
| GET | `/api/entregas/recorridos` | Recorridos realizados |
| POST | `/api/entregas/iniciar` | Iniciar una salida |
| POST | `/api/entregas/entregar` | Entregar en la siguiente parada |
| POST | `/api/entregas/finalizar` | Terminar la salida |
| POST | `/api/mensajes` | Buzón de mensajes entre sedes (solo con transporte HTTP) |

Los errores devuelven HTTP 400 con `{ "mensaje": "explicación" }`. Realizar un pedido siempre devuelve 200 con `aceptado: true/false` y el motivo.

## Estructura del repositorio

- `src/ConviTEC.Estructuras`: colecciones y algoritmos propios.
- `src/ConviTEC.Modelo`: entidades (Producto, Sede, Pedido, Venta, RecorridoEntrega…).
- `src/ConviTEC.Logica`: reglas de una sede (inventario, pedidos, ventas, estadísticas, asignación de proveedores).
- `src/ConviTEC.Persistencia`: lectura y escritura de los JSON de cada sede.
- `src/ConviTEC.Grafo` (proyecto `ConviTEC.Grado`, para no chocar con la clase `Grafo`): grafo, Dijkstra y recorridos de entrega.
- `src/ConviTEC.Mensajeria`: mensajes entre sedes, transportes (RabbitMQ, HTTP y memoria) y protocolo de reservas.
- `src/ConviTEC.Web`: API REST y página web (HTML, CSS y JavaScript en `wwwroot`).
- `tests/ConviTEC.Tests`: pruebas unitarias e integradas (xUnit).
- `datos_ejemplo/`: sedes de la red, rutas del mapa e inventarios iniciales.
- `scripts/`: script para levantar las sedes.
- `docs/`: diagramas UML (`docs/uml`), capturas de la interfaz y documento de diseño.

## Diagramas UML

Vista general por capas (los diagramas de clases detallados de cada proyecto están en **[docs/uml](docs/uml/README.md)**):

![Vista general de ConviTEC](docs/uml/img/01_vista_general.png)

| Diagrama | Contenido |
|---|---|
| [Estructuras](docs/uml/img/02_estructuras.png) | ListaDinamica, Pila, Cola, TablaHash, ArbolAVL, MergeSort |
| [Modelo](docs/uml/img/03_modelo.png) | Producto, Pedido, Venta, ItemInventario, RecorridoEntrega… |
| [Lógica](docs/uml/img/04_logica.png) | SedeLocal, inventarios, pedidos, ventas, estadísticas |
| [Grafo y rutas](docs/uml/img/05_grafo_rutas.png) | Grafo (matriz de adyacencia), Dijkstra, planificador, recorridos |
| [Mensajería](docs/uml/img/06_mensajeria.png) | Transportes, procesador, protocolo de reservas en dos fases |
| [Mensajes](docs/uml/img/07_mensajes.png) | Formato de los mensajes entre sedes |
| [Persistencia](docs/uml/img/08_persistencia.png) | Almacenes JSON |
| [Web](docs/uml/img/09_web.png) | ContextoSede y controladores REST |

## Problemas comunes

| Síntoma | Solución |
|---|---|
| `dotnet` no se reconoce | Falta el .NET 8 SDK, o no se reabrió PowerShell después de instalarlo |
| `You must install or update .NET to run this application` | Instale .NET 8 o defina `$env:DOTNET_ROLL_FORWARD="Major"` |
| PowerShell no deja ejecutar el script | Use el comando completo con `-ExecutionPolicy Bypass` |
| `docker` no se reconoce o "No se pudo iniciar RabbitMQ" | Abra Docker Desktop y espere a que diga *Engine running* |
| `port is already allocated` al crear RabbitMQ | El contenedor ya existe: use `docker start rabbitmq` |
| "No se llega a ... en el puerto 5672" | Revise que ambas computadoras estén en la misma red, la IP sea la correcta, Docker esté corriendo en la computadora 1, la VPN esté apagada y la regla de firewall exista |
| Encabezado en rojo ("Sin conexión: trabaja sola") | RabbitMQ estaba apagado al abrir esa sede: enciéndalo y vuelva a abrir la sede |
| "Address already in use" | Esa sede ya está abierta en otra ventana. Ciérrela o use `Stop-Process -Name ConviTEC.Web -Force` |
| La página no carga | La sede todavía está arrancando: espere unos segundos y recargue (F5) |
| Falta una sede en el *Catálogo de la red* | Esa sede está apagada o se abrió antes que las demás: reiníciela con las otras ya abiertas |
| Pedido cancelado por "tiempo agotado" | La sede proveedora no está abierta, está conectada a otro RabbitMQ o está lenta (se puede aumentar `TiempoEsperaMs`) |
| Error "El archivo está dañado: …json" | Un JSON se editó a mano con un error: corríjalo o borre `data/<SEDE>/` para reiniciar esa sede |

## Ramas

- `main`: versiones estables
- `development`: integración de avances
- `feature/<nombre>`: trabajo individual; se integra a `development` mediante Pull Request
