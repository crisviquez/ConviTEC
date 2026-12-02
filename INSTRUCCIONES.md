# ConviTEC: instrucciones completas

Guía para instalar, ejecutar, usar y entender ConviTEC. El [README](README.md) tiene el resumen; aquí está el detalle. Si solo quiere levantar las sedes rápido, vea **[COMO_EJECUTAR.md](COMO_EJECUTAR.md)**.

**Contenido**

1. [Requisitos e instalación](#1-requisitos-e-instalación)
2. [Ejecutar el sistema](#2-ejecutar-el-sistema)
3. [Ejecutar en dos o más computadoras](#3-ejecutar-en-dos-o-más-computadoras)
4. [Uso de la interfaz web](#4-uso-de-la-interfaz-web)
5. [Datos, configuración y archivos](#5-datos-configuración-y-archivos)
6. [Pruebas](#6-pruebas)
7. [Arquitectura y explicación del código](#7-arquitectura-y-explicación-del-código)
8. [API REST](#8-api-rest)
9. [Solución de problemas](#9-solución-de-problemas)

---

## 1. Requisitos e instalación

### 1.1 Software necesario

| Programa | Para qué | Cómo comprobarlo |
|---|---|---|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | Compilar y ejecutar | `dotnet --list-sdks` |
| Navegador (Chrome, Edge o Firefox) | Interfaz de cada sede | — |
| [Docker Desktop](https://www.docker.com/products/docker-desktop) | Levantar RabbitMQ (solo para el modo con broker) | `docker --version` |
| Git | Clonar el repositorio | `git --version` |

> **Si solo tiene un runtime más nuevo (por ejemplo .NET 10):** el proyecto apunta a .NET 8. Antes de ejecutar, defina en PowerShell `$env:DOTNET_ROLL_FORWARD = "Major"`; en bash, `export DOTNET_ROLL_FORWARD=Major`.

### 1.2 Obtener el código y compilar

```powershell
git clone <url-del-repositorio>
cd <carpeta-del-repositorio>
git checkout development
dotnet build ConviTEC.sln
```

Si la compilación termina con `Build succeeded`, todo está listo. La primera vez se descargan los paquetes NuGet (RabbitMQ.Client y xUnit), por lo que se necesita internet.

### 1.3 Instalar RabbitMQ con Docker (una sola vez)

1. Instale Docker Desktop. Si lo pide, acepte activar **WSL 2** y reinicie la computadora.
2. Abra Docker Desktop y espere a que diga **Engine running**.
3. Cree el contenedor de RabbitMQ:

   ```powershell
   docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
   ```

4. Compruebe que funciona: abra http://localhost:15672 (usuario `guest`, contraseña `guest`).

Comandos útiles:

```powershell
docker ps                 # ver si está corriendo
docker start rabbitmq     # encenderlo otro día (no hay que volver a crearlo)
docker stop rabbitmq      # apagarlo
docker rm -f rabbitmq     # borrarlo por completo
```

---

## 2. Ejecutar el sistema

Cada sede es **un programa independiente**. Para tener las cuatro sedes hay que levantar cuatro instancias, cada una con su puerto:

| Sede | Código | Puerto | Dirección |
|---|---|---|---|
| Liberia | `LIB` | 5001 | http://127.0.0.1:5001 |
| Alajuela | `ALA` | 5002 | http://127.0.0.1:5002 |
| San José | `SJO` | 5003 | http://127.0.0.1:5003 |
| Limón | `LIM` | 5004 | http://127.0.0.1:5004 |

### 2.1 Opción A: con RabbitMQ (la del enunciado)

1. Asegúrese de que RabbitMQ está corriendo (`docker ps`).
2. Desde la raíz del repositorio:

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1
   ```

   El script compila y abre **una ventana por sede**. En cada ventana debe aparecer `Mensajería: RabbitMQ (localhost)`.
3. Abra en el navegador las direcciones de la tabla anterior. Lo más cómodo es una pestaña por sede.

### 2.2 Opción B: sin RabbitMQ (pruebas en una sola computadora)

Las sedes se envían los mensajes directamente por HTTP (alternativa evaluada en el documento de diseño):

```powershell
powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Transporte Http
```

### 2.3 Opción C: una sede a mano

```powershell
dotnet run --project src/ConviTEC.Web -- --Sede LIB
dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Http
dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Ninguno   # sin mensajería
```

Todo lo que va después de `--` son opciones de la aplicación (vea la sección 5.3).

### 2.4 Detener

- Cierre la ventana de cada sede o presione `Ctrl + C` en ella. Al cerrar, la sede guarda sus archivos; de todas formas, se guarda después de cada operación.
- Si quedaron procesos abiertos: `Stop-Process -Name ConviTEC.Web -Force`.

### 2.5 Script `iniciar_sedes.ps1`

| Parámetro | Valor por defecto | Ejemplo |
|---|---|---|
| `-Sedes` | `LIB,ALA,SJO,LIM` | `-Sedes LIB,SJO` (solo dos sedes) |
| `-Transporte` | `RabbitMQ` | `-Transporte Http` |
| `-RabbitHost` | `localhost` | `-RabbitHost 192.168.1.20` |
| `-RabbitUsuario` / `-RabbitContrasena` | `guest` si el host es local; `convitec` / `convitec123` si es remoto | `-RabbitUsuario otro -RabbitContrasena clave` |
| `-IniciarRabbit` | (apagado) | Arranca el contenedor `rabbitmq` en Docker (lo crea si no existe), espera a que esté listo y crea el usuario `convitec` |
| `-SinCompilar` | (apagado) | No compila antes de abrir las sedes |

Además, cada ventana define `DOTNET_ROLL_FORWARD=Major`. Si RabbitMQ está en otra computadora, el script comprueba primero que se llegue al puerto 5672. Al terminar, muestra la IP de esta computadora.

---

## 3. Ejecutar en dos o más computadoras

Ejemplo: la **computadora 1** tiene RabbitMQ y las sedes LIB y ALA; la **computadora 2** tiene SJO y LIM. Ambas están en la misma red.

**Una sola vez (preparación):**

1. Computadora 2: instale Git y el **.NET 8 SDK**, clone el repositorio y compile (`dotnet build ConviTEC.sln`). No necesita Docker.
2. Computadora 1, PowerShell **como administrador**: abra el puerto de RabbitMQ (y los de las sedes, si quiere abrir sus páginas desde la otra computadora):

   ```powershell
   New-NetFirewallRule -DisplayName "ConviTEC" -Direction Inbound -Protocol TCP -LocalPort 5672,15672,5001-5004 -Action Allow -Profile Any
   ```

   `-Profile Any` hace que la regla también sirva en redes "Públicas" (por ejemplo, el hotspot de un celular).

**Cada vez que se inicia:**

1. Computadora 1 (abra Docker Desktop primero):

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes LIB,ALA -IniciarRabbit
   ```

   El script arranca RabbitMQ, crea el usuario `convitec` (RabbitMQ no permite `guest` desde otra máquina), abre las sedes y **muestra la IP de esta computadora**.
2. Computadora 2, con la IP que mostró la computadora 1:

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes SJO,LIM -RabbitHost 192.168.1.20
   ```

   Si no llega a RabbitMQ, el script se detiene y lo dice, en lugar de abrir sedes desconectadas.

Con RabbitMQ **no hace falta editar `sedes.json`**: de la `Url` solo se usa el puerto. Cada sede debe estar abierta en **una sola** computadora a la vez (comparten la cola `sede.<CODIGO>`).

**Alternativa sin RabbitMQ (transporte HTTP):** aquí la `Url` sí se usa para enviar los mensajes. Ponga la IP real de cada sede en `datos_ejemplo/sedes.json` (igual en ambas computadoras), abra los puertos 5001–5004 en las dos y use `-Transporte Http`.

**Compruebe:**
   - En cada sede, el encabezado debe mostrar la etiqueta verde de RabbitMQ.
   - En la pestaña *Catálogo de la red* de cualquier sede deben aparecer las columnas LIB, ALA, SJO y LIM con cantidades.
   - En el panel de RabbitMQ (http://IP:15672) se ven las colas `sede.LIB`, `sede.ALA`, `sede.SJO` y `sede.LIM`.

---

## 4. Uso de la interfaz web

Cada sede tiene **su propio tema de colores** con la misma estructura: Liberia en terracota (atardecer guanacasteco), Alajuela en verde hoja y amarillo mango, San José en azul profundo y gris piedra, y Limón en turquesa y amarillo caribeño. El tema se aplica solo: al cargar `/api/sede`, `app.js` pone la clase `sede-LIB` (o `sede-ALA`, `sede-SJO`, `sede-LIM`) en `<body>`.

- **Encabezado (rótulo):** nombre de la sede, estado de la mensajería (punto verde = conectada; rojo = la sede trabaja sola; al pasar el mouse se ve el detalle) y la hora de la próxima salida del vehículo.
- **Toldo:** la franja de 4 colores bajo el rótulo, con una sede por color. La sede actual ocupa más espacio, y cada color es un enlace que abre la página de esa sede.
- Se puede abrir una pestaña directamente con `#pedido`, `#entregas`, `#pedidos`, `#ventas`, `#inventario`, `#catalogo` o `#estadisticas`; por ejemplo, http://127.0.0.1:5003/#entregas.

| Pestaña | Qué se hace |
|---|---|
| **Hacer pedido** | Elegir el producto y la cantidad, presionar **Agregar** (si el producto se repite, se suman las cantidades), elegir dónde se entrega y presionar **Enviar pedido**. A la derecha aparece el **comprobante**: dice si se aceptó o por qué se rechazó, qué sedes aportaron y el total. Los destinos sin ruta aparecen marcados "(sin ruta desde esta sede)". |
| **Entregas** | En el panel del vehículo: **Iniciar salida** (11:00 o 15:00); **Entregar en la siguiente parada** (Dijkstra elige el destino más cercano y entrega todos sus pedidos); **Terminar recorrido**. **Simular recorrido (1 min = 1 s)** hace todo el recorrido solo: el camión avanza por el grafo a 1 segundo por cada minuto de ruta, con un reloj simulado (hora de salida + minutos) y una barra de progreso, y al llegar a cada destino entrega con el mismo endpoint que el botón manual. Se puede detener en cualquier momento. Abajo se ven el grafo con el camino resaltado en el color de la sede, la siguiente parada, los pedidos por entregar, el plan completo y los recorridos hechos. |
| **Pedidos** | Historial con filtros (Todos, Pendientes, Entregados, Cancelados) y el motivo de cada cancelación. |
| **Ventas** | Total de ingresos en grande y cada venta con fecha, origen (pedido o mostrador), producto, cantidad, precio y monto. |
| **Inventario** | Recibir mercadería, venta en mostrador y producto nuevo; tabla del inventario (existencias, reservadas, disponibles); búsqueda por código (Enter). |
| **Catálogo de la red** | Todos los productos de ConviTEC con lo disponible en cada sede. |
| **Estadísticas** | Producto estrella destacado y los 5 pedidos de menor rendimiento. |

**Cambiar los colores de una sede:** en `src/ConviTEC.Web/wwwroot/css/estilos.css`, sección 2 "Temas por sede", cada sede tiene un bloque de 5 variables (`--principal`, `--principal-oscuro`, `--acento`, `--fondo`, `--suave`). Basta con cambiar esos valores. Si cambia `--principal`, cambie también el `--color-XXX` de esa sede en la sección 1, para que el toldo coincida. `--principal` lleva texto blanco encima, así que debe ser un color oscuro.

**Fuentes:** Bricolage Grotesque (títulos y cifras) y Public Sans (texto), desde Google Fonts. Sin internet, la página usa Segoe UI o Arial y sigue funcionando igual.

### Demostración sugerida para la defensa

1. En **Liberia**, pida leche (solo existe en otras sedes) con destino **Cañas**: se acepta y en *Catálogo de la red* de cualquier sede se ve que bajó la leche de San José.
2. En **Liberia**, pida cualquier producto con destino **Cartago**: se cancela con el motivo "no existe una ruta" y las reservas se liberan (revise *Inventario*: reservadas = 0).
3. En **San José**, haga pedidos a Heredia, Cartago (dos) y Turrialba. En *Entregas* inicie la salida y entregue paso a paso: Heredia → Cartago → Turrialba, 145 min en total.
4. Revise *Ventas* y *Estadísticas*.
5. Cierre una sede y vuelva a abrirla: los datos siguen ahí.

---

## 5. Datos, configuración y archivos

### 5.1 Archivos de datos de cada sede (`data/<SEDE>/`)

| Archivo | Contenido |
|---|---|
| `inventario.json` | Productos de la sede con `Cantidad` y `Reservada` |
| `pedidos.json` | Todos los pedidos (pendientes, entregados y cancelados) con su motivo |
| `ventas.json` | Ventas con fecha, precio, monto e id de pedido |
| `inventario_global.json` | Última copia conocida de lo disponible en las otras sedes |
| `recorridos.json` | Salidas de entrega, incluida la que esté en curso |

- La carpeta `data/` **no se sube a Git**.
- Si la carpeta de una sede no existe, su inventario inicial se copia de `datos_ejemplo/<SEDE>/inventario.json`.
- **Volver a los datos iniciales:** cierre las sedes y borre `data/` (o solo `data/LIB/`, por ejemplo).

### 5.2 Archivos de configuración de la red (`datos_ejemplo/`)

- `sedes.json`: cada sede con `Codigo`, `Nombre`, `Ubicacion` (provincia), `Vertice` (nombre del lugar en el grafo) y `Url`.
- `rutas.json`: cada ruta con `Origen`, `Destino`, `Ruta` (código) y `Tiempo` en minutos.

**Si cambian las sedes o las rutas en la defensa**, se editan estos dos archivos; no hay que tocar el código. Reglas:
- El `Vertice` de cada sede debe existir en `rutas.json`.
- Si se agrega una sede nueva, conviene crear `datos_ejemplo/<CODIGO>/inventario.json` (si no, empieza vacía).
- Los nombres de los lugares pueden escribirse con o sin tilde.

### 5.3 Opciones de la aplicación (`src/ConviTEC.Web/appsettings.json`)

Cualquier opción se cambia por línea de comandos con `-- --Clave valor`.

| Clave | Por defecto | Para qué |
|---|---|---|
| `Sede` | `SJO` | Código de la sede que levanta esta instancia |
| `Transporte` | `RabbitMQ` | `RabbitMQ`, `Http` o `Ninguno` |
| `RabbitMQ:Host` | `localhost` | IP o nombre del servidor RabbitMQ |
| `RabbitMQ:Usuario` / `RabbitMQ:Contrasena` | `guest` / `guest` | Credenciales del broker |
| `Archivos:Datos` | `../../data` | Carpeta de datos (relativa a `src/ConviTEC.Web`) |
| `Archivos:Ejemplos` | `../../datos_ejemplo` | Inventarios iniciales |
| `Archivos:Sedes` / `Archivos:Rutas` | `../../datos_ejemplo/…` | Sedes de la red y grafo |
| `TiempoEsperaMs` | `8000` | Cuánto se esperan las respuestas de reserva de otras sedes |
| `urls` | según `sedes.json` | Forzar otra dirección o puerto, por ejemplo `--urls http://0.0.0.0:6000` |

---

## 6. Pruebas

```powershell
dotnet test tests/ConviTEC.Tests                                           # todas (164)
dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GrafoTests"  # una clase
dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName=ConviTEC.Tests.GrafoTests.Dijkstra_LiberiaACanas_Es65"   # una prueba
```

| Grupo | Archivos |
|---|---|
| Estructuras | `EstructurasTests`, `EstructurasCasosTests`, `ListaDinamicaCasosTests` |
| Inventario, pedidos y ventas | `InventarioLocalTests`, `InventarioGlobalTests`, `GestorPedidosTests`, `SedeLocalTests`, `ModeloVentasTests`, `EstadisticasTests`, `AsignadorProveedoresTests` |
| Persistencia | `PersistenciaTests`, `PersistenciaCasosTests`, `SemillaDatosTests`, `PersistenciaRecorridosTests` |
| Grafo y entregas | `GrafoTests`, `PlanificadorEntregasTests`, `GestorRecorridosTests` |
| Comunicación entre sedes | `MensajeriaTests`, `GestorPedidosDistribuidosTests` (usan un bus en memoria que simula varias sedes) |

Ayudantes: `RedDePrueba` (grafo de la tabla del enunciado), `SedeDePrueba` (una sede completa conectada al bus en memoria) y `UtilPruebas` (buscar archivos del repositorio).

---

## 7. Arquitectura y explicación del código

Los diagramas UML están en [docs/uml](docs/uml/README.md) y el documento de diseño en `docs/Documento_de_Diseno_ConviTEC.docx`.

### 7.1 Capas y dependencias

![Vista general](docs/uml/img/01_vista_general.png)

- Cada capa solo usa a las que están debajo de ella. La interfaz web no tiene reglas de negocio: traduce peticiones HTTP a llamadas de `Logica`, `Grado` y `Mensajeria`.
- **Reglas del curso:** sin `List<T>` ni `Dictionary` en la lógica, sin LINQ ni `Sort()`, sin lambdas, `??`, `?.`, ternarios, `switch` de expresión ni `!x` (se escribe `== false`). `List<T>` solo aparece en los DTO de `Persistencia`, porque `System.Text.Json` la necesita. Los DTO de mensajes y de la API usan arreglos.

### 7.2 Estructuras de datos (`ConviTEC.Estructuras`, persona A)

| Estructura | Dónde se usa | Por qué |
|---|---|---|
| `ListaDinamica<T>` (arreglo que crece al doble) | Historiales, resultados, listas de sedes | Acceso por índice O(1), agregar O(1) amortizado |
| `ArbolAVL<T>` | Inventario local, catálogo global, ingresos por producto | **Estructura jerárquica** del enunciado: búsqueda O(log n) garantizada; el recorrido en orden da el catálogo ordenado |
| `TablaHash<T>` (encadenamiento) | Pedidos por id, índices y alias del grafo, sedes caídas | Búsqueda O(1) promedio |
| `Cola<T>` | Buzón del transporte HTTP | Orden de llegada |
| `Pila<T>` | Reconstruir el camino de Dijkstra | Invierte el camino (destino → origen) |
| `MergeSort` | Peores pedidos, orden de sedes proveedoras | O(n log n), estable, propio |

### 7.3 Lógica de una sede (`ConviTEC.Logica`, persona A)

- `SedeLocal` agrupa `InventarioLocal`, `GestorPedidos`, `RegistroVentas` y `Estadisticas`.
- **Reservas:** Disponible = Cantidad − Reservada. `ReservarDetalles` reserva todo o nada; `ConfirmarDetalles` descuenta; `LiberarDetalles` devuelve.
- `GestorPedidos`: lista de pendientes, historial completo y tabla hash por id. Los ids son `SEDE-0001`…; los cancelados también quedan en el historial.
- `RegistroVentas`: al entregar un pedido se crea una venta por producto, con `IdPedido`.
- `Estadisticas`:
  - `ProductoEstrella()` acumula los ingresos en un AVL y devuelve el mayor.
  - `PeoresPedidos(n)` ordena los rendimientos (monto ÷ minutos) con MergeSort.
- `AsignadorProveedores` une los productos repetidos y decide de qué sede sale cada unidad: primero la local y luego las otras, de la que más tiene a la que menos.

### 7.4 Grafo y entregas (`ConviTEC.Grado`, persona B)

- `Grafo`: matriz `int[,]` que crece al doble; 0 = sin ruta.
  - Los nombres se comparan sin tildes ni mayúsculas.
  - Los alias (`LIB` → `Liberia (Sede)`) vienen de `sedes.json`.
- `Dijkstra(origen)`: arreglos de distancias, anteriores y visitados, O(V²). Distancia infinita = inalcanzable (así se detecta Guanacaste aislado).
- `PlanificadorEntregas`:
  - `CalcularSiguienteParada` hace un paso del algoritmo voraz.
  - `Planificar` simula todo el recorrido sin entregar nada.
- `GestorRecorridos`:
  - Inicia la salida, entrega el siguiente punto (marca los pedidos como entregados y registra las ventas) y mueve el vehículo.
  - Al no quedar destinos alcanzables, finaliza y registra el tiempo total.
  - El `TiempoTraslado` de un pedido es el tiempo acumulado del recorrido al llegar a su destino.

### 7.5 Mensajería (`ConviTEC.Mensajeria`, persona B)

| Mensaje | Qué hace la sede que lo recibe |
|---|---|
| `SolicitarSincronizacion` | Envía su inventario completo a quien lo pidió (al arrancar) |
| `SincronizarInventario` | Actualiza su copia del inventario global |
| `SolicitarReserva` | Reserva todo o nada en su inventario y responde |
| `RespuestaReserva` | Aceptada o rechazada y el motivo (lo recibe quien pidió) |
| `ConfirmarReserva` | Descuenta lo reservado |
| `CancelarReserva` | Libera lo reservado |

**Protocolo de reserva en dos fases** (`CoordinadorReservasDistribuidas`):
1. Se pide reserva a cada sede proveedora y se esperan las respuestas (`TiempoEsperaMs`).
2. Si todas aceptan y hay ruta, se confirma. Si no, se cancela solo en las sedes que aceptaron.
3. Si una aceptación llega tarde, se cancela automáticamente.

`GestorPedidosDistribuidos.RealizarPedido` hace el flujo completo: validar → asignar → reservar local y remoto → verificar ruta → confirmar o cancelar con motivo.

**Concurrencia:** todo cambio sobre la sede se hace dentro de `lock (sedeLocal)`, compartido por la API y el hilo de mensajes. Los pedidos de una sede se registran de uno en uno.

### 7.6 Persistencia (`ConviTEC.Persistencia`)

- `AlmacenSede`, `AlmacenGlobal` y `AlmacenRecorridos` convierten las estructuras a DTO y viceversa.
- `ArchivoJson` escribe primero a un `.tmp`, para no dejar archivos a medias.
- Un archivo dañado lanza `InvalidDataException` con la ruta.
- `SemillaDatos` copia el inventario de ejemplo y `ConfiguracionRed` lee `sedes.json`.

### 7.7 Web (`ConviTEC.Web`, persona C)

- `Program` lee las opciones, crea el `ContextoSede` y lo registra como servicio único. También elige el puerto según `sedes.json`.
- `ContextoSede` arma la sede en este orden: sedes → datos → grafo → mensajería → gestores. También guarda los archivos después de cada cambio.
- Controladores en `Controllers/`; `Dtos/Convertidor` pasa de estructuras propias a arreglos para el JSON.
- Frontend en `wwwroot`: `index.html` (pestañas e íconos SVG), `css/estilos.css` (base común + un tema de colores por sede), `js/app.js` (lógica de la interfaz) y `js/grafo.js` (dibujo del grafo).

---

## 8. API REST

| Método | Ruta | Uso |
|---|---|---|
| GET | `/api/sede` | Datos de la sede, estado de la mensajería, próxima salida y sedes de la red |
| GET | `/api/inventario` | Inventario local ordenado por código |
| GET | `/api/inventario/{codigo}` | Buscar un producto |
| POST | `/api/inventario/unidades` | `{codigoProducto, cantidad}`: incorporar unidades |
| POST | `/api/inventario/productos` | `{codigo, nombre, descripcion, categoria, precio, cantidad}`: producto nuevo |
| POST | `/api/inventario/ventas` | `{codigoProducto, cantidad}`: venta en mostrador |
| GET | `/api/catalogo` | Catálogo global con lo disponible por sede |
| GET | `/api/pedidos` | Historial de pedidos |
| GET | `/api/pedidos/pendientes` | Pedidos pendientes |
| POST | `/api/pedidos` | `{destino, productos:[{codigoProducto, cantidad}]}`: realizar pedido |
| GET | `/api/ventas` | Historial de ventas e ingresos |
| GET | `/api/estadisticas/estrella` | Producto estrella |
| GET | `/api/estadisticas/peores?cantidad=5` | Peores pedidos |
| GET | `/api/rutas/grafo` | Vértices y aristas |
| GET | `/api/rutas/destinos` | Lugares y si son alcanzables desde la sede |
| GET | `/api/rutas/camino?destino=X&origen=Y` | Camino más corto |
| GET | `/api/entregas` | Ubicación del vehículo, recorrido en curso, siguiente punto y pendientes |
| GET | `/api/entregas/plan` | Plan completo desde la ubicación actual |
| GET | `/api/entregas/recorridos` | Recorridos realizados |
| POST | `/api/entregas/iniciar` | Iniciar una salida |
| POST | `/api/entregas/entregar` | Entregar en el siguiente punto |
| POST | `/api/entregas/finalizar` | Terminar la salida |
| POST | `/api/mensajes` | Buzón de mensajes (solo con transporte HTTP) |

Los errores devuelven HTTP 400 con `{ "mensaje": "explicación" }`. Realizar un pedido siempre devuelve 200 con `aceptado: true/false` y el motivo.

---

## 9. Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| `You must install or update .NET to run this application` | Falta el runtime de .NET 8 | Instalar .NET 8, o `$env:DOTNET_ROLL_FORWARD="Major"` |
| La sede dice "Sin conexión con RabbitMQ" | Docker o el contenedor está apagado | Abrir Docker Desktop, `docker start rabbitmq` y reiniciar la sede |
| `docker` no se reconoce | Docker Desktop no está abierto | Abrirlo y esperar a "Engine running" |
| `port is already allocated` al crear RabbitMQ | El contenedor ya existe | `docker start rabbitmq` |
| "Failed to bind to address … address already in use" | Ya hay una sede con ese puerto | `Stop-Process -Name ConviTEC.Web -Force` |
| La página no carga | La sede aún está arrancando | Esperar unos segundos y recargar (F5) |
| El catálogo global no muestra otra sede | Esa sede está apagada o no se ha sincronizado | Encenderla; al arrancar, cada sede pide y envía su inventario |
| Pedido cancelado: "Sin respuesta de: SJO (tiempo agotado)" | La sede proveedora está apagada o lenta | Encenderla o aumentar `TiempoEsperaMs` |
| Error "El archivo está dañado: …json" | Un JSON se editó a mano con un error | Corregirlo o borrar `data/<SEDE>/` para reiniciar esa sede |
| En otra computadora no conecta | Firewall o usuario guest | Sección 3, pasos 2 y 3 |
| `ExecutionPolicy` impide correr el script | Política de PowerShell | Usar `powershell -ExecutionPolicy Bypass -File …` como se indica |
