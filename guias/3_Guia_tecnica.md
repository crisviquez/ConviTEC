# Guía técnica de ConviTEC

Explicación del proyecto para desarrolladores y para cualquier persona que quiera entender **cómo funciona por dentro**: la arquitectura, qué hace cada archivo, cómo fluyen los datos, el protocolo entre sedes, la concurrencia, la persistencia y cómo extenderlo.

- ¿Cómo se usa la aplicación? Vea [1_Guia_del_cliente.md](1_Guia_del_cliente.md).
- ¿Quién hizo qué y cómo se estudia? Vea [2_Division_de_trabajo.md](2_Division_de_trabajo.md).
- ¿El detalle de cada función? Está en las guías [2A](2A_Persona_A_Kevin.md), [2B](2B_Persona_B_Felipe.md) y [2C](2C_Persona_C_Cris.md), y en `guia_equipo/`.

---

## Contenido

1. [Visión general](#1-visión-general)
2. [Tecnologías y restricciones](#2-tecnologías-y-restricciones)
3. [Arquitectura por capas](#3-arquitectura-por-capas)
4. [Mapa del repositorio, archivo por archivo](#4-mapa-del-repositorio-archivo-por-archivo)
5. [Arquitectura en ejecución](#5-arquitectura-en-ejecución)
6. [Configuración](#6-configuración)
7. [Modelo de datos](#7-modelo-de-datos)
8. [Persistencia: archivos y formatos](#8-persistencia-archivos-y-formatos)
9. [Flujo 1: arranque de una sede](#9-flujo-1-arranque-de-una-sede)
10. [Flujo 2: un pedido entre sedes](#10-flujo-2-un-pedido-entre-sedes)
11. [Flujo 3: el recorrido de entrega](#11-flujo-3-el-recorrido-de-entrega)
12. [Flujo 4: sincronización del catálogo](#12-flujo-4-sincronización-del-catálogo)
13. [Protocolo de mensajes](#13-protocolo-de-mensajes)
14. [Concurrencia](#14-concurrencia)
15. [Manejo de errores y fallos](#15-manejo-de-errores-y-fallos)
16. [API REST](#16-api-rest)
17. [Frontend](#17-frontend)
18. [Algoritmos y complejidad](#18-algoritmos-y-complejidad)
19. [Pruebas](#19-pruebas)
20. [Compilar, ejecutar y depurar](#20-compilar-ejecutar-y-depurar)
21. [Cómo extender el sistema](#21-cómo-extender-el-sistema)
22. [Convenciones de código](#22-convenciones-de-código)
23. [Flujo de trabajo con Git](#23-flujo-de-trabajo-con-git)
24. [Limitaciones conocidas y mejoras posibles](#24-limitaciones-conocidas-y-mejoras-posibles)
25. [Glosario técnico](#25-glosario-técnico)

---

## 1. Visión general

ConviTEC es un **sistema distribuido de inventario y pedidos** para 4 tiendas (sedes): Liberia (LIB), Alajuela (ALA), San José (SJO) y Limón (LIM).

**Principios de diseño:**

| Principio | Cómo se cumple |
|---|---|
| **Cada sede es independiente** | Un proceso `ConviTEC.Web` por sede, con su propio puerto, sus propios archivos en `data/<SEDE>/` y su propia página |
| **Solo se comunican por mensajes** | Ninguna sede lee archivos ni memoria de otra. Todo pasa por `ITransporteMensajes` (RabbitMQ, HTTP o memoria) |
| **Consistencia de los pedidos** | Reserva en dos fases: todo o nada, con tiempo de espera y cancelación de respuestas tardías |
| **Catálogo global eventual** | Cada sede guarda una **copia** del inventario de las demás, actualizada por mensajes |
| **Estructuras propias** | Ninguna colección nativa (`List`, `Dictionary`, `Sort`) en la lógica |
| **Nada quemado en el código** | Sedes en `sedes.json`, rutas en `rutas.json`, opciones en `appsettings.json` o argumentos |

**Lo que hace:**
- pedidos con productos de varias sedes;
- planificación de entregas con Dijkstra (salidas a las 11:00 y 15:00);
- ventas en mostrador;
- estadísticas (producto estrella y peores pedidos);
- persistencia en JSON;
- interfaz web con un tema de color por sede.

---

## 2. Tecnologías y restricciones

| Componente | Tecnología |
|---|---|
| Lenguaje y plataforma | C# sobre **.NET 8** (`net8.0`) |
| Servidor web | ASP.NET Core (Kestrel), controladores MVC |
| Mensajería | **RabbitMQ** (paquete `RabbitMQ.Client 6.8.1`), con HTTP directo como alternativa |
| Serialización | `System.Text.Json` (solo para leer y escribir) |
| Frontend | HTML + CSS + JavaScript **vanilla**, sin frameworks ni compilación. Fuentes: Bricolage Grotesque y Public Sans (Google Fonts) |
| Pruebas | **xUnit 2.9.2**, `Microsoft.NET.Test.Sdk 17.12.0` |
| Diagramas | PlantUML (`docs/uml/*.puml`) |
| Broker en desarrollo | Docker: `rabbitmq:3-management` |

**Restricciones del curso** (CE1103, `instrucciones.txt`) que condicionan el estilo:
- Sin colecciones nativas en la lógica; los arreglos `T[]` sí están permitidos. `List<T>` solo en los DTO de persistencia, porque `System.Text.Json` la necesita.
- Sin lambdas, LINQ, `?.`, `??`, ternarios, `switch` de expresión, *pattern matching*, miembros con `=>` ni `!x` (se escribe `== false`).
- Llaves siempre. Sin comentarios XML `///`.
- En JavaScript: sin funciones flecha ni ternarios.

Por eso verá, por ejemplo, `RabbitMqMensajero.AlLlegarMensaje` como método con nombre en lugar de una lambda, y `if / else if` en lugar de `switch` en `ProcesadorMensajes.Procesar`.

---

## 3. Arquitectura por capas

### 3.1 Dependencias entre proyectos (de los `.csproj`)

```
ConviTEC.Estructuras        (sin dependencias)
        ▲
ConviTEC.Modelo             → Estructuras
        ▲
ConviTEC.Logica             → Estructuras, Modelo
        ▲               ▲
        │               └── ConviTEC.Persistencia → Estructuras, Modelo, Logica
ConviTEC.Grado              → Estructuras, Modelo, Logica          (carpeta src/ConviTEC.Grafo)
        ▲
ConviTEC.Mensajeria         → Estructuras, Modelo, Logica, Grado   (+ RabbitMQ.Client)
        ▲
ConviTEC.Web                → Logica, Persistencia, Mensajeria, Grado

tests/ConviTEC.Tests        → todos
```

Las dependencias van **en un solo sentido** (sin ciclos):
- la lógica no sabe que existen archivos, mensajes ni web;
- la persistencia no conoce la mensajería;
- solo `ConviTEC.Web` conoce todo, y lo arma en `ContextoSede`.

### 3.2 Responsabilidad de cada capa

| Capa | Responsabilidad | Ejemplo de clase |
|---|---|---|
| Estructuras | Colecciones y algoritmos genéricos | `ArbolAVL<T>`, `TablaHash<T>`, `MergeSort` |
| Modelo | Entidades del dominio (datos) | `Pedido`, `ItemInventario`, `RecorridoEntrega` |
| Lógica | Reglas de **una** sede | `SedeLocal`, `InventarioLocal`, `AsignadorProveedores` |
| Persistencia | JSON ↔ estructuras | `AlmacenSede`, `ArchivoJson` |
| Grado | Red de rutas, Dijkstra, recorridos | `Grafo`, `PlanificadorEntregas`, `GestorRecorridos` |
| Mensajería | Comunicación entre sedes y pedidos distribuidos | `ProcesadorMensajes`, `CoordinadorReservasDistribuidas` |
| Web | Composición, API REST y página | `ContextoSede`, `PedidosController`, `app.js` |

**Nota sobre el nombre `Grado`:** la carpeta es `src/ConviTEC.Grafo`, pero el proyecto y el namespace son `ConviTEC.Grado`. Con el namespace `ConviTEC.Grafo`, la clase `Grafo` chocaría con el nombre del namespace.

Diagrama: `docs/uml/img/01_vista_general.png`.

---

## 4. Mapa del repositorio, archivo por archivo

```
KFC/
├── ConviTEC.sln                       Solución con los 8 proyectos
├── README.md                          Presentación, ejecución rápida, UML, ramas
├── INSTRUCCIONES.md                   Manual completo (instalación, uso, código, API, problemas)
├── COMO_EJECUTAR.md                   Guía rápida para 1 o 2 computadoras
├── README_GRAFO_MENSAJERIA.md         Uso de la API de grafo y mensajería desde código
├── datos_ejemplo/
│   ├── sedes.json                     Las 4 sedes: código, nombre, provincia, vértice, URL
│   ├── rutas.json                     Las 15 rutas del enunciado (13 lugares)
│   └── LIB|ALA|SJO|LIM/inventario.json   Inventario inicial de cada sede
├── data/<SEDE>/                       Datos en ejecución (git-ignorado, se crea solo)
├── scripts/iniciar_sedes.ps1          Abre las sedes (y RabbitMQ) en ventanas
├── docs/
│   ├── uml/*.puml + img/              14 diagramas
│   ├── capturas/                      Capturas de la interfaz
│   └── Documento_de_Diseno_ConviTEC.docx
├── guia_equipo/                       Guía interna archivo por archivo
├── guias/                             Guías del cliente, división de trabajo y esta guía
├── src/
│   ├── ConviTEC.Estructuras/          (ver 4.1)
│   ├── ConviTEC.Modelo/               (ver 4.2)
│   ├── ConviTEC.Logica/               (ver 4.3)
│   ├── ConviTEC.Persistencia/         (ver 4.4)
│   ├── ConviTEC.Grafo/                (ver 4.5)  proyecto ConviTEC.Grado
│   ├── ConviTEC.Mensajeria/           (ver 4.6)
│   └── ConviTEC.Web/                  (ver 4.7)
└── tests/ConviTEC.Tests/              (ver 4.8)
```

### 4.1 `ConviTEC.Estructuras`

| Archivo | Contenido |
|---|---|
| `ListaDinamica.cs` | `ListaDinamica<T>`: arreglo que se duplica al llenarse. `Agregar`, `Obtener`, `Establecer`, `BuscarIndice`, `EliminarEn`, `Cantidad`, `EstaVacia` |
| `Pila.cs` | `Pila<T>` (LIFO) sobre `ListaDinamica`: `Apilar`, `Desapilar`, `Tope` |
| `Cola.cs` | `Cola<T>` (FIFO) sobre `ListaDinamica`: `Encolar`, `Desencolar`, `Frente` |
| `TablaHash.cs` | `TablaHash<T>` con claves `string`: 16 cubetas por defecto, encadenamiento, hash polinomial ×31. `Insertar` (reemplaza), `Obtener`, `Contiene`, `Eliminar` |
| `EntradaHash.cs` | Par clave–valor de la tabla |
| `ArbolAVL.cs` | `ArbolAVL<T>` con claves `string` (`CompareOrdinal`): `Insertar` (reemplaza si existe), `Buscar` (iterativo), `ObtenerValoresEnOrden`, `Altura`, `Cantidad`; rotaciones simples y dobles |
| `NodoAVL.cs` | Nodo: `Clave`, `Valor`, `Izquierda`, `Derecha`, `Altura` |
| `MergeSort.cs` | `MergeSort.Ordenar<T>(ListaDinamica<T>) where T : IComparable<T>`: estable, O(n log n) |

### 4.2 `ConviTEC.Modelo`

| Archivo | Clases |
|---|---|
| `Producto.cs` | `Producto` (código, nombre, descripción, categoría, precio; `IComparable` por código) |
| `Sede.cs` | `Sede` (código, nombre, ubicación) |
| `ItemInventario.cs` | `ItemInventario` (`Producto`, `Cantidad`, `Reservada`, `Disponible` calculado) |
| `DetallePedido.cs` | `DetallePedido` (código, cantidad, precio unitario, `MontoTotal`) |
| `Pedido.cs` | `Pedido` + enum `EstadoPedido { Pendiente, Entregado, Cancelado }` |
| `Venta.cs` | `Venta` (con `IdPedido`; vacío = mostrador) |
| `ProductoGlobal.cs` | `ProductoGlobal` + `ExistenciaSede` |
| `IngresoProducto.cs` | Acumulador para el producto estrella |
| `RendimientoPedido.cs` | Monto ÷ traslado, comparable |
| `RecorridoEntrega.cs` | `RecorridoEntrega`, `ParadaRealizada`, enum `EstadoRecorrido { EnCurso, Finalizado }` |

### 4.3 `ConviTEC.Logica`

| Archivo | Contenido |
|---|---|
| `SedeLocal.cs` | Fachada de una sede y **objeto de bloqueo**: `ReservarDetalles` (todo o nada), `ConfirmarDetalles`, `LiberarDetalles`, `AceptarPedido`, `RegistrarPedidoCancelado`, `EntregarPedido`, `VenderDirecto` |
| `InventarioLocal.cs` | AVL de `ItemInventario`: `RegistrarProducto`, `Consultar`, `AgregarUnidades`, `Reservar`, `LiberarReserva`, `ConfirmarReserva`, `Descontar`, `ListarOrdenado` |
| `InventarioGlobal.cs` | AVL de `ProductoGlobal`: `ActualizarExistencia`, `ActualizarDesdeInventario`, `Consultar`, `ListarCatalogo`, `SedesConDisponibilidad` |
| `GestorPedidos.cs` | `pendientes` (lista), `historial` (lista), `porId` (hash): `GenerarId`, `Agregar`, `Buscar`, `Obtener*`, `MarcarEntregado`, `Cancelar` |
| `RegistroVentas.cs` | `Registrar`, `RegistrarPedidoEntregado`, `ObtenerTodas`, `TotalIngresos` |
| `Estadisticas.cs` | `ProductoEstrella` (AVL acumulador), `PeoresPedidos(n)` (MergeSort) |
| `AsignadorProveedores.cs` | `NormalizarSolicitud` (une repetidos, valida, pone precios) y `Asignar` (local primero, luego las demás de mayor a menor disponible); `AsignacionProveedores`, `OpcionProveedor` |

### 4.4 `ConviTEC.Persistencia`

| Archivo | Contenido |
|---|---|
| `ArchivoJson.cs` | `Leer` (null si no existe) y `Escribir` atómico (`.tmp` y luego mover) |
| `DtosPersistencia.cs` | `ItemInventarioDto`, `PedidoDto`, `DetallePedidoDto`, `VentaDto` |
| `AlmacenSede.cs` | `inventario.json`, `pedidos.json`, `ventas.json`: `GuardarTodo`, `CargarSede` y métodos por archivo, con validación |
| `AlmacenGlobal.cs` | `inventario_global.json` |
| `AlmacenRecorridos.cs` | `recorridos.json` (incluye DTO propios del recorrido y sus paradas) |
| `SemillaDatos.cs` | `SembrarInventario`: copia `datos_ejemplo/<SEDE>/inventario.json` si la sede es nueva |
| `ConfiguracionRed.cs` | `CargarSedes(sedes.json)`, `Buscar`; `SedeConfigurada` (Sede + Vertice + Url) |

### 4.5 `ConviTEC.Grado` (carpeta `ConviTEC.Grafo`)

| Archivo | Contenido |
|---|---|
| `Grafo.cs` | `Grafo`: matriz de adyacencia `int[,]`, índices por nombre normalizado, alias; `AgregarVertice`, `AgregarArista`, `BuscarIndice`, `ObtenerNombreOficial`, `RegistrarAlias`, `ObtenerAristas`, `ObtenerPeso`, `Dijkstra`, `CargarDesdeJson`/`CargarDesdeTexto`. También `ResultadoDijkstra` (`ObtenerDistancia`, `EsAlcanzable`, `ObtenerCamino`) y `AristaGrafo` |
| `PlanificadorEntregas.cs` | `CalcularSiguienteParada` (un paso voraz) y `Planificar` (simulación completa sin modificar nada); `ParadaEntrega`, `ResultadoPlanEntrega` |
| `GestorRecorridos.cs` | Salidas reales: `ProximaSalida`, `IniciarRecorrido`, `CalcularSiguiente`, `EntregarSiguiente`, `FinalizarRecorrido`, `PlanCompleto`, `RecorridoActual` |

### 4.6 `ConviTEC.Mensajeria`

| Archivo | Contenido |
|---|---|
| `Mensajes.cs` | `TiposMensaje` (6 constantes), sobre `Mensaje`, DTO de cada mensaje, `DetalleMensaje`, `ConversorDetalles` |
| `ITransporteMensajes.cs` | `Publicar<T>`, `IniciarConsumidor`, `CodigoSede`, `Descripcion`, `EstaConectado` |
| `RabbitMqMensajero.cs` | Exchange directo `convitec.sedes`, colas durables `sede.<COD>`, `BasicQos(1)`, ack manual |
| `TransporteHttp.cs` | POST a `<url>/api/mensajes`; buzón con `Cola` + hilo trabajador; sedes caídas en pausa 15 s; `SedeNoDisponibleException` |
| `TransporteMemoria.cs` | `BusMemoria` + `TransporteMemoria` para pruebas; `Apagar`/`Encender` |
| `ProcesadorMensajes.cs` | Envía y recibe mensajes y los aplica a la sede dentro de `lock (sedeLocal)`; eventos `RespuestaReservaRecibida` y `EstadoCambiado` |
| `CoordinadorReservasDistribuidas.cs` | Reserva en dos fases: `Iniciar`, `EsperarRespuestas`, `Confirmar`, `Cancelar`; cancelación de respuestas tardías |
| `GestorPedidosDistribuidos.cs` | `RealizarPedido`: flujo completo del pedido; `ResultadoPedido` |

### 4.7 `ConviTEC.Web`

| Archivo | Contenido |
|---|---|
| `Program.cs` | Punto de entrada: opciones, `ContextoSede`, puerto, singleton, archivos estáticos, eventos de inicio y cierre |
| `appsettings.json` | Valores por defecto (ver [sección 6](#6-configuración)) |
| `Servicios/OpcionesSede.cs` | Lectura de la configuración y rutas absolutas |
| `Servicios/ContextoSede.cs` | **Raíz de composición**: crea y conecta todas las piezas de una sede; `Guardar`, `AvisarCambioInventario`, `AlIniciar`, `AlCerrar` |
| `Dtos/SolicitudesApi.cs` | Cuerpos de los POST |
| `Dtos/RespuestasApi.cs` | Respuestas de la API (con arreglos) |
| `Dtos/Convertidor.cs` | Estructuras propias → respuestas |
| `Controllers/ControladorBase.cs` | `Contexto` + `Error(mensaje)` |
| `Controllers/{Sede,Inventario,Catalogo,Pedidos,Ventas,Estadisticas,Rutas,Entregas,Mensajes}Controller.cs` | Los 23 endpoints |
| `wwwroot/index.html` | Estructura, pestañas, íconos SVG (`<symbol>`) |
| `wwwroot/css/estilos.css` | 13 secciones; variables y 4 temas por sede |
| `wwwroot/js/app.js` | Lógica de la interfaz (estado, `fetch`, render, simulación) |
| `wwwroot/js/grafo.js` | Disposición por fuerzas, SVG del grafo y animación del camión |

### 4.8 `tests/ConviTEC.Tests`

19 clases de prueba (164 pruebas) + 3 ayudantes (`RedDePrueba`, `SedeDePrueba`, `UtilPruebas`). Detalle en la [sección 19](#19-pruebas).

---

## 5. Arquitectura en ejecución

### 5.1 Despliegue

```
          Computadora 1                                 Computadora 2
┌────────────────────────────────┐            ┌────────────────────────────────┐
│ ConviTEC.Web --Sede LIB :5001  │            │ ConviTEC.Web --Sede SJO :5003  │
│ ConviTEC.Web --Sede ALA :5002  │            │ ConviTEC.Web --Sede LIM :5004  │
│ RabbitMQ (Docker) :5672/:15672 │◄──AMQP─────┤                                │
└────────────────────────────────┘            └────────────────────────────────┘
   navegador → http://127.0.0.1:5001 …           navegador → http://127.0.0.1:5003 …
```

- Cada sede escucha en `0.0.0.0:<puerto>`; el puerto sale de la URL en `sedes.json`.
- Con **RabbitMQ**, cada sede solo necesita conocer el broker. Con **HTTP**, cada sede necesita la URL de las demás (`sedes.json`).

Diagrama: `docs/uml/img/11_despliegue.png`.

### 5.2 Dentro de un proceso de sede

```
                 ┌────────────────────── ContextoSede (singleton) ─────────────────────┐
 navegador ──►   │  Controllers ──lock(Sede)──► SedeLocal ◄──lock(sedeLocal)── Procesador │ ◄── hilo de mensajes
 (hilos de       │      │                         ▲                          Mensajes   │     (RabbitMQ consumer
  ASP.NET)       │      ▼                         │                              ▲      │      o hilo de TransporteHttp)
                 │  GestorPedidosDistribuidos ────┘ ── Coordinador ──────────────┘      │
                 │  GestorRecorridos ─► Grafo                                         │
                 │  Guardar() ──► AlmacenSede / AlmacenGlobal / AlmacenRecorridos ─► data/<SEDE>/*.json
                 └────────────────────────────────────────────────────────────────────┘
```

**Hilos:**

| Hilo | Qué hace |
|---|---|
| Hilos del servidor ASP.NET (pool) | Atienden las peticiones del navegador (y, en modo HTTP, los POST de `/api/mensajes`) |
| Hilo consumidor de RabbitMQ | Entrega los mensajes de la cola `sede.<COD>` de uno en uno (`BasicQos(1)`) |
| Hilo trabajador de `TransporteHttp` | Saca mensajes de su `Cola` y los procesa en orden |

Todos convergen en `SedeLocal`, protegida por un único candado ([sección 14](#14-concurrencia)).

---

## 6. Configuración

### 6.1 Opciones (`appsettings.json` ← sobrescritas por la línea de comandos)

| Clave | Por defecto | Para qué |
|---|---|---|
| `Sede` | `SJO` | Código de esta instancia |
| `Transporte` | `RabbitMQ` | `RabbitMQ`, `Http` o cualquier otro valor = sin mensajería |
| `RabbitMQ:Host` / `Usuario` / `Contrasena` | `localhost` / `guest` / `guest` | Conexión al broker |
| `Archivos:Datos` | `../../data` | Carpeta de datos (una subcarpeta por sede) |
| `Archivos:Ejemplos` | `../../datos_ejemplo` | Origen de la semilla |
| `Archivos:Sedes` | `../../datos_ejemplo/sedes.json` | Sedes de la red |
| `Archivos:Rutas` | `../../datos_ejemplo/rutas.json` | Grafo |
| `TiempoEsperaMs` | `8000` | Espera máxima de respuestas de reserva |
| `--urls` | (del `sedes.json`) | Fuerza otra dirección |

Las rutas relativas se resuelven desde la carpeta del proyecto web.

Ejemplo:
```powershell
dotnet run --project src/ConviTEC.Web -- --Sede LIM --Transporte Http --Archivos:Datos C:\temp\pruebas
```

### 6.2 `sedes.json`
```json
[
  { "Codigo": "LIB", "Nombre": "Liberia", "Ubicacion": "Guanacaste", "Vertice": "Liberia (Sede)", "Url": "http://127.0.0.1:5001" },
  …
]
```
- `Vertice` une la sede con un lugar del grafo y se registra como alias (`LIB` → `Liberia (Sede)`).
- `Url` da el puerto de escucha y, en modo HTTP, la dirección de destino de los mensajes.

### 6.3 `rutas.json`
```json
[
  { "Origen": "Liberia (Sede)", "Destino": "Cañas", "Ruta": "R01", "Tiempo": 65 },
  …
]
```
- Grafo **no dirigido** y ponderado en minutos.
- Los vértices se crean al aparecer en una ruta.
- Se rechazan tiempos ≤ 0 y lazos (origen = destino).

---

## 7. Modelo de datos

```
Producto ◄── ItemInventario (Cantidad, Reservada, Disponible = C − R)      ← InventarioLocal (AVL)
Producto ◄── ProductoGlobal ──► ExistenciaSede[] (sede, disponible)        ← InventarioGlobal (AVL)

Pedido (Id "LIB-0001", Estado, CodigoSedeOrigen, CodigoDestino = lugar del grafo,
        Detalles: DetallePedido[], SedesParticipantes, TiempoTraslado, Motivo)
   │ 1..*                                                                   ← GestorPedidos
   ▼
DetallePedido (CodigoProducto, Cantidad, PrecioUnitario)

Venta (CodigoSede, CodigoProducto, Cantidad, PrecioUnitario, Fecha, IdPedido)  ← RegistroVentas

RecorridoEntrega (Id "SJO-R001", Salida, Estado, UbicacionActual, TiempoTotal)
   └── ParadaRealizada[] (Destino, Minutos, MinutosAcumulados, Camino, IdsPedidos) ← GestorRecorridos
```

**Ciclo de vida de un pedido:**

```
                 ┌──── Asignar incompleto / reserva falla / sin ruta / sede no responde ───► Cancelado (Motivo)
crear (en memoria)┤
                 └──── todo aceptado + ruta ──► Pendiente ──EntregarSiguiente──► Entregado (TiempoTraslado)
                                                                                    └─► genera Ventas
```

**Ciclo de una unidad de inventario:**

```
Disponible ──Reservar──► Reservada ──ConfirmarReserva──► fuera del inventario (Cantidad −)
                              └──LiberarReserva──► Disponible
Disponible ──Descontar (mostrador)──► fuera del inventario
```

Diagrama: `docs/uml/img/03_modelo.png`.

---

## 8. Persistencia: archivos y formatos

### 8.1 Archivos de una sede (`data/<SEDE>/`)

| Archivo | Escritor | Contenido |
|---|---|---|
| `inventario.json` | `AlmacenSede` | `ItemInventarioDto[]` |
| `pedidos.json` | `AlmacenSede` | `PedidoDto[]`: **historial completo** con estado |
| `ventas.json` | `AlmacenSede` | `VentaDto[]` |
| `inventario_global.json` | `AlmacenGlobal` | Filas (producto, sede, disponible) |
| `recorridos.json` | `AlmacenRecorridos` | Recorridos y paradas (incluido el que esté en curso) |

### 8.2 Ejemplos

`inventario.json`:
```json
[
  { "Codigo": "AGU01", "Nombre": "Agua mineral 600ml", "Descripcion": "Botella de agua mineral de 600 ml",
    "Categoria": "Bebidas", "Precio": 800, "Cantidad": 40, "Reservada": 0 }
]
```

`pedidos.json`:
```json
[
  { "Id": "LIB-0001", "FechaCreacion": "2026-11-30T23:27:00", "Estado": "Entregado",
    "CodigoSedeOrigen": "LIB", "CodigoDestino": "Cañas", "TiempoTraslado": 65, "Motivo": null,
    "SedesParticipantes": ["SJO", "LIB"],
    "Detalles": [ { "CodigoProducto": "LEC01", "Cantidad": 6, "PrecioUnitario": 1250 } ] }
]
```

`ventas.json`:
```json
[
  { "CodigoSede": "LIB", "CodigoProducto": "LEC01", "Cantidad": 6, "PrecioUnitario": 1250,
    "FechaVenta": "2026-11-30T23:27:10", "IdPedido": "LIB-0001" }
]
```

### 8.3 Cuándo se guarda y cómo se carga

- **Guardar:** después de **cada** operación que cambia algo (API o mensaje), `ContextoSede.Guardar()` escribe los 5 archivos dentro de `lock (Sede)`. También al cerrar.
- **Escritura atómica:** `ArchivoJson.Escribir` escribe `x.json.tmp` y luego lo mueve sobre `x.json`. Una caída nunca deja un archivo a medias.
- **Cargar:** JSON → DTO → **validación** → estructuras propias:
  - el AVL del inventario (restaurando `Reservada`);
  - `GestorPedidos.Agregar` por cada pedido, que reconstruye `pendientes` según el estado;
  - el `GestorRecorridos` con su recorrido en curso.
- **Errores:** JSON dañado o datos inválidos (código vacío, negativos, `Reservada > Cantidad`, duplicados) → `InvalidDataException` con la ruta. La sede no arranca hasta corregirlo o borrar la carpeta.
- **Semilla:** si `data/<SEDE>/inventario.json` no existe, se copia de `datos_ejemplo/<SEDE>/`.

---

## 9. Flujo 1: arranque de una sede

```
Program.Main
 ├─ OpcionesSede.Leer(configuración + argumentos)
 ├─ ContextoSede.Crear(opciones)
 │   1. ConfiguracionRed.CargarSedes(sedes.json) → busca la sede propia (error si no está)
 │   2. SemillaDatos.SembrarInventario (solo la primera vez)
 │   3. AlmacenSede.CargarSede → SedeLocal (AVL, listas, hash)
 │      AlmacenGlobal.Cargar → InventarioGlobal; ActualizarDesdeInventario(propia sede)
 │   4. Grafo.CargarDesdeJson(rutas.json) + RegistrarAlias(código → vértice) por sede
 │   5. AlmacenRecorridos.Cargar → GestorRecorridos
 │   6. CrearTransporte: RabbitMqMensajero | TransporteHttp | ninguno
 │      (si RabbitMQ falla: sin mensajería, EstadoMensajeria lo explica)
 │   7. ProcesadorMensajes(+ EstablecerSedesRed) → CoordinadorReservasDistribuidas → Procesador.Iniciar()
 │   8. GestorPedidosDistribuidos; eventos EstadoCambiado → Guardar()
 ├─ Kestrel escucha en 0.0.0.0:<puerto de sedes.json>
 └─ ApplicationStarted → AlIniciar → Procesador.AnunciarInicio()
        ├─ SincronizarInventario (cada producto) → a todas las demás
        └─ SolicitarSincronizacion → a todas las demás (responden con su inventario)
```

El anuncio va en `ApplicationStarted` porque, en modo HTTP, las respuestas llegan como POST: el servidor tiene que estar escuchando.

---

## 10. Flujo 2: un pedido entre sedes

**Caso:** Liberia pide 6 leches (LEC01) y 25 cafés (CAF01) para Cañas. LIB tiene 20 cafés y ninguna leche; SJO tiene de ambos.

```
Navegador LIB        API LIB              GestorPedidosDistribuidos (LIB)        SJO
    │ POST /api/pedidos │                          │                               │
    │──────────────────►│ RealizarPedido ─────────►│ 1. destino existe en el grafo │
    │                   │                          │ 2. NormalizarSolicitud + Id   │
    │                   │                          │    Asignar: CAF 20 LIB + 5 SJO│
    │                   │                          │             LEC  6 SJO        │
    │                   │                          │ 3a. ReservarDetalles(20 CAF)  │
    │                   │                          │ 3b. Coordinador.Iniciar ──SolicitarReserva──►│ ReservarDetalles
    │                   │                          │     EsperarRespuestas(8 s) ◄─RespuestaReserva(ok)─│ (+ sincroniza)
    │                   │                          │ 4. Dijkstra(LIB).EsAlcanzable(Cañas) = sí
    │                   │                          │ 5. AceptarPedido (confirma lo local, Pendiente)
    │                   │                          │    Coordinador.Confirmar ──ConfirmarReserva──►│ ConfirmarDetalles
    │                   │                          │    SincronizarLocales → SincronizarInventario a todas
    │                   │◄─ ResultadoPedido ───────│    EstadoCambiado → Guardar()
    │◄── 200 {aceptado} │
```

**Ramas de fallo** (todas terminan en **Cancelado** con `Motivo` y sin reservas pendientes):

| Dónde | Causa | Qué se deshace |
|---|---|---|
| 1 | Destino inexistente o vacío | Nada (no se crea el pedido) |
| 2 | Producto inexistente o cantidad inválida | Nada |
| 2 | No alcanza en toda la red | Nada (se registra Cancelado sin reservar) |
| 3a | El inventario local cambió | Nada |
| 3b | Una sede rechaza, no responde en 8 s o no se puede contactar | Libera lo local; `CancelarReserva` a las que aceptaron |
| 4 | Destino inalcanzable (otro componente del grafo) | Igual que 3b |

**Respuesta tardía:** si SJO responde "aceptada" después de que LIB canceló, `Coordinador.AlRecibirRespuesta` ve que el pedido ya no está esperando y le envía `CancelarReserva`. Así no quedan unidades reservadas para siempre.

Diagrama: `docs/uml/img/10_secuencia_pedido.png`.

---

## 11. Flujo 3: el recorrido de entrega

```
POST /api/entregas/iniciar
  └─ GestorRecorridos.IniciarRecorrido: valida (no hay otro en curso, hay pendientes)
       → RecorridoEntrega SJO-R001, Salida = ProximaSalida(ahora), Ubicación = vértice de la sede

POST /api/entregas/entregar   (repetido)
  └─ GestorRecorridos.EntregarSiguiente
       1. PlanificadorEntregas.CalcularSiguienteParada(ubicación, pendientes)
            Dijkstra(ubicación) → destino pendiente con menor distancia
            agrupa los pedidos del mismo vértice
       2. acumulado = TiempoTotal + minutos del tramo
       3. por pedido: SedeLocal.EntregarPedido(id, acumulado)
            → GestorPedidos.MarcarEntregado + RegistroVentas.RegistrarPedidoEntregado
       4. agrega ParadaRealizada; Ubicación = destino
       5. si no queda nada alcanzable → finaliza (Estado = Finalizado)
  └─ ContextoSede.Guardar()

POST /api/entregas/finalizar  → termina aunque queden pedidos (pasan a la próxima salida)
GET  /api/entregas/plan       → Planificar (vista previa, no modifica nada)
```

**Ejemplo verificado** (San José → Heredia, Cartago ×2, Turrialba):
- Heredia: 20 min.
- Cartago: 85 acumulados (2 pedidos juntos).
- Turrialba: 145 acumulados.
- **Total: 145 min.** Cada pedido guarda como `TiempoTraslado` el acumulado al llegar a su destino.

La **simulación** de la página (`app.js simularRecorrido`) no calcula rutas. Anima el camino que devuelve `/api/entregas` y luego llama a `/api/entregas/entregar`, igual que el botón manual.

Diagrama: `docs/uml/img/12_actividad_recorrido.png`.

---

## 12. Flujo 4: sincronización del catálogo

```
Cambio de inventario en LIM (unidades, venta, producto nuevo, reserva confirmada o cancelada)
  └─ ContextoSede.AvisarCambioInventario / ProcesadorMensajes.SincronizarProductos
       ├─ actualiza su propio InventarioGlobal
       └─ SincronizarInventario { CodigoSede: "LIM", CodigoProducto, …, Disponible } → LIB, ALA, SJO
             └─ en cada una: InventarioGlobal.ActualizarExistencia → Guardar()
```

- Es **consistencia eventual**: el catálogo de una sede puede ir unos milisegundos (o, si otra sede está apagada, más tiempo) detrás de la realidad.
- **No hay riesgo de vender de más:** la reserva siempre la decide la sede dueña del inventario, con su dato real. El catálogo global solo se usa para **elegir** a quién pedir.
- Al arrancar, `SolicitarSincronizacion` hace que las demás reenvíen todo su inventario.

---

## 13. Protocolo de mensajes

### 13.1 Sobre

```json
{ "Tipo": "SolicitarReserva", "CodigoSedeEmisor": "LIB", "Contenido": "<JSON del mensaje concreto>" }
```

### 13.2 Tipos

| Tipo | DTO y campos | Emisor → receptor | Efecto en el receptor |
|---|---|---|---|
| `SolicitarReserva` | `SolicitudReservaMensaje { IdPedido, CodigoSedeSolicitante, CodigoSedeProveedor, Detalles[] }` | Pedido → proveedora | `ReservarDetalles` (todo o nada) → responde |
| `RespuestaReserva` | `RespuestaReservaMensaje { IdPedido, CodigoSedeProveedor, CodigoSedeSolicitante, Aceptada, Motivo, Detalles[] }` | Proveedora → pedido | Evento al coordinador |
| `ConfirmarReserva` | `ConfirmarReservaMensaje { IdPedido, CodigoSedeSolicitante, CodigoSedeProveedor, Detalles[] }` | Pedido → proveedora | `ConfirmarDetalles` + sincroniza |
| `CancelarReserva` | `CancelarReservaMensaje { … mismos campos }` | Pedido → proveedora | `LiberarDetalles` + sincroniza |
| `SincronizarInventario` | `SincronizarInventarioMensaje { CodigoSede, CodigoProducto, Nombre, Descripcion, Categoria, Precio, Disponible }` | Cualquiera → todas | `InventarioGlobal.ActualizarExistencia` |
| `SolicitarSincronizacion` | `SolicitarSincronizacionMensaje { CodigoSedeSolicitante }` | La que arranca → todas | Responde con `PublicarInventarioCompleto` |

`DetalleMensaje { CodigoProducto, Cantidad, PrecioUnitario }`. `Detalles` viaja también en la respuesta, para poder cancelar una reserva tardía sin buscar nada.

### 13.3 Transportes

| | RabbitMQ | HTTP | Memoria |
|---|---|---|---|
| Uso | Producción | Una computadora sin broker | Pruebas |
| Destino | Exchange directo `convitec.sedes`, cola `sede.<COD>` (clave = código) | POST `<url>/api/mensajes` | `BusMemoria.Entregar` |
| Durabilidad | Cola durable + mensaje persistente: **espera** si la sede está apagada | No: si la sede está apagada, falla (y queda en pausa 15 s) | No |
| Orden | `BasicQos(1)` + ack manual | `Cola` + un hilo | Síncrono |
| Mensaje dañado | `BasicNack(requeue: false)` | Se registra y se descarta | — |

La comparación de alternativas está en el documento de diseño (RabbitMQ 4,55 contra HTTP 3,45) y en `docs/uml/img/14_alternativas_comunicacion.png`.

---

## 14. Concurrencia

| Candado | Dónde | Protege |
|---|---|---|
| `lock (sedeLocal)` / `lock (Contexto.Sede)` (**el mismo objeto**) | Controladores, `ProcesadorMensajes`, `GestorPedidosDistribuidos`, `ContextoSede.Guardar`, `Convertidor` | Todo el estado de la sede: inventario, pedidos, ventas, global y recorridos |
| `lock (candadoPedidos)` | `GestorPedidosDistribuidos.RealizarPedido` | Serializa los pedidos **propios** (ids únicos, sin carreras entre dos pedidos locales) |
| `lock (candado)` | `CoordinadorReservasDistribuidas` | Estados de reserva por pedido |
| `lock (candado)` / `lock (candadoCaidas)` | `TransporteHttp` | Buzón (`Monitor.Wait/Pulse`) y tabla de sedes caídas |
| `lock (candadoPublicar)` | `RabbitMqMensajero` | El canal AMQP no es seguro entre hilos |

**Reglas clave:**
1. **Un solo candado para la sede.** La API y el hilo de mensajes nunca modifican la sede al mismo tiempo.
2. **No se retiene el candado de la sede mientras se esperan respuestas remotas** (hasta 8 s). `RealizarPedido` toma `lock (sedeLocal)` en bloques cortos (asignar, reservar local, aceptar o cancelar) y lo suelta para esperar. Si lo retuviera:
   - la sede no podría atender reservas que le piden otras sedes;
   - dos sedes que se piden algo mutuamente se trabarían (**interbloqueo**).
3. **Mensajes de uno en uno** (`BasicQos(1)` o la cola HTTP). Si dos sedes piden el último café a la vez, la segunda reserva ve `Disponible` = 0 y se rechaza.
4. **Respuesta antes que sincronización:** el procesador responde `RespuestaReserva` antes de avisar a las demás, porque quien pidió está esperando con un límite de tiempo.

---

## 15. Manejo de errores y fallos

| Situación | Comportamiento |
|---|---|
| Entrada inválida en la API | `ArgumentException` → `ControladorBase.Error` → **400** `{ "mensaje": "…" }` (sin "(Parameter 'x')") |
| Producto no encontrado por código | **404** |
| Pedido rechazado o cancelado | **200** con `aceptado: false` y el motivo (es un resultado de negocio, no un error) |
| RabbitMQ no disponible al arrancar | La sede arranca **sin mensajería**; la insignia roja lo explica; los pedidos que necesitan otras sedes se cancelan con un motivo claro |
| Sede proveedora apagada (RabbitMQ) | El mensaje espera en su cola; la sede que pide cancela a los 8 s; cuando la proveedora vuelve, reserva y responde tarde → recibe `CancelarReserva` |
| Sede proveedora apagada (HTTP) | El envío falla de inmediato → el pedido se cancela; la sede queda en pausa 15 s |
| Mensaje dañado | Se descarta sin reencolar (no bloquea la cola) |
| JSON de datos dañado | `InvalidDataException` al arrancar, con la ruta |
| Caída durante la escritura | El archivo anterior queda intacto (`.tmp` + mover) |
| Sede no está en `sedes.json`, o vértice inexistente | El programa termina con el error en la consola |

---

## 16. API REST

Base: `http://127.0.0.1:<puerto>`. JSON en camelCase.

| Método | Ruta | Cuerpo / parámetros | Respuesta |
|---|---|---|---|
| GET | `/api/sede` | — | Código, nombre, ubicación, vértice, mensajería, `mensajeriaConectada`, `proximaSalida`, `sedes[]` |
| GET | `/api/inventario` | — | Inventario local ordenado |
| GET | `/api/inventario/{codigo}` | — | Un producto (404 si no existe) |
| POST | `/api/inventario/unidades` | `{ codigoProducto, cantidad }` | `{ mensaje }` |
| POST | `/api/inventario/productos` | `{ codigo, nombre, descripcion, categoria, precio, cantidad }` | `{ mensaje }` |
| POST | `/api/inventario/ventas` | `{ codigoProducto, cantidad }` | `{ mensaje }` |
| GET | `/api/catalogo` | — | Productos con `existencias[]` por sede y `total` |
| GET | `/api/pedidos` | — | Historial |
| GET | `/api/pedidos/pendientes` | — | Pendientes |
| POST | `/api/pedidos` | `{ destino, productos: [{ codigoProducto, cantidad }] }` | `{ aceptado, mensaje, pedido }` |
| GET | `/api/ventas` | — | `{ ventas[], totalIngresos }` |
| GET | `/api/estadisticas/estrella` | — | `{ hayVentas, codigoProducto, nombre, unidadesVendidas, ingreso }` |
| GET | `/api/estadisticas/peores` | `?cantidad=5` | Peores pedidos con `rendimiento` |
| GET | `/api/rutas/grafo` | — | `vertices[]`, `aristas[]`, `sedes[]` |
| GET | `/api/rutas/destinos` | — | Lugares con `alcanzable` y `minutos` desde la sede |
| GET | `/api/rutas/camino` | `?destino=X&origen=Y` | Camino más corto |
| GET | `/api/entregas` | — | Ubicación, recorrido actual, `siguiente`, `pendientes` |
| GET | `/api/entregas/plan` | — | `paradas[]`, `tiempoTotal`, `inalcanzables[]` |
| GET | `/api/entregas/recorridos` | — | Historial de recorridos |
| POST | `/api/entregas/iniciar` | — | Recorrido creado |
| POST | `/api/entregas/entregar` | — | `{ mensaje, recorrido }` |
| POST | `/api/entregas/finalizar` | — | Recorrido finalizado |
| POST | `/api/mensajes` | `Mensaje` | 200 (solo con transporte HTTP; si no, 503) |

---

## 17. Frontend

### 17.1 Estructura

- **Una sola página** (`index.html`) con 7 `<section class="seccion">`. Las pestañas muestran una y ocultan las demás (clase `oculto`). El `#hash` de la URL permite enlaces directos (`/#entregas`).
- **Estado en memoria** (`app.js`, objeto `estado`): sede, catálogo, destinos, grafo, líneas del pedido, filtro y simulación.
- **Comunicación:** `pedirJson` y `enviarJson` (envoltorios de `fetch`). Los errores de la API se convierten en `Error(mensaje)` y se muestran con `mostrarAviso`.
- **Renderizado:** se arma HTML como texto y se asigna a `innerHTML`. Todo dato pasa por `esc()` (evita inyección de HTML).
- **Refresco:** cada 15 s, el encabezado y las pestañas de consulta.

### 17.2 Tema por sede

```
cargarSede() ── GET /api/sede ──► document.body.className = "sede-" + codigo
estilos.css:  body.sede-LIM { --principal: #0E6B6B; --principal-oscuro: …; --acento: …; --fondo: …; --suave: … }
              el resto del CSS solo usa var(--principal), var(--fondo)…
```

- El **toldo** (franja de 4 colores) se genera desde `sedes[]` con clases `toldo-<COD>` y enlaza a la URL de cada sede.
- El **grafo SVG** no escribe colores: `grafo.js` asigna clases (`arista-camino`, `lugar-sede`, …) y el CSS aplica el tema.
- Una sede sin tema definido usa el gris por defecto de `:root`.

### 17.3 Grafo y simulación

- `calcularPosiciones`: disposición por fuerzas (repulsión entre todos los pares, resortes con largo ideal = 40 + 9·√minutos, gravedad hacia el centro, 700 iteraciones con "temperatura" decreciente), y luego escala a 640×470. Se calcula una vez.
- `simularRecorrido` → `animarTramo`: cada 50 ms calcula los minutos transcurridos (`performance.now()`, 1 min = 1 s), interpola la posición con `puntoEnCamino` según los minutos de cada arista y mueve el `<g id="vehiculoSimulado">`. Al llegar, `POST /api/entregas/entregar`.
- Las esperas usan `Promise` + `setTimeout` con funciones con nombre (sin funciones flecha).

### 17.4 CSS (13 secciones)

1 variables · 2 temas por sede · 3 base · 4 encabezado y toldo · 5 pestañas · 6 títulos y bloques · 7 paneles · 8 formularios y botones · 9 tablas y estados · 10 comprobante · 11 entregas y grafo · 12 estadísticas · 13 pantallas pequeñas.

---

## 18. Algoritmos y complejidad

| Operación | Estructura o algoritmo | Complejidad |
|---|---|---|
| Buscar, insertar producto | AVL | O(log n) garantizado |
| Catálogo ordenado | Recorrido en orden del AVL | O(n) |
| Buscar pedido por id, vértice por nombre | Tabla hash | O(1) promedio |
| Agregar a la lista | `ListaDinamica` (duplica) | O(1) amortizado |
| Desencolar mensaje | `Cola` sobre lista | O(n) (con pocos mensajes) |
| Peores pedidos, proveedores, inventario ordenado | MergeSort | O(n log n), estable |
| Camino más corto | Dijkstra con arreglos | O(V²) |
| Siguiente parada | Dijkstra + recorrido de pendientes | O(V² + P) |
| Plan completo | Hasta P pasos de lo anterior | O(P·(V² + P)) |
| Reservar un pedido | Por cada línea, búsqueda en el AVL | O(k log n) |
| Disposición del grafo (frontend) | Fuerzas, 700 iteraciones | O(700·(V² + E)) una vez |

**Por qué estas decisiones:**
- **AVL vs. árbol por categorías:** la operación dominante es buscar por código (comparativa 4,10 contra 3,20).
- **AVL vs. BST simple:** los códigos se cargan ordenados desde JSON, y un BST degeneraría a O(n).
- **Dijkstra O(V²) sin heap:** V = 13; más simple y verificable.
- **MergeSort vs. QuickSort:** peor caso garantizado y estabilidad.

---

## 19. Pruebas

**164 pruebas xUnit**, todas sin lambdas (`try/catch` + `bool lanzo`).

| Área | Clases (pruebas) |
|---|---|
| Estructuras | `EstructurasTests` (7), `EstructurasCasosTests` (13), `ListaDinamicaCasosTests` (4) |
| Lógica | `InventarioLocalTests` (8), `InventarioGlobalTests` (8), `GestorPedidosTests` (8), `SedeLocalTests` (11), `ModeloVentasTests` (13), `EstadisticasTests` (7), `AsignadorProveedoresTests` (8) |
| Persistencia | `PersistenciaTests` (4), `PersistenciaCasosTests` (10), `SemillaDatosTests` (4), `PersistenciaRecorridosTests` (7) |
| Grafo y entregas | `GrafoTests` (17), `PlanificadorEntregasTests` (8), `GestorRecorridosTests` (8) |
| Distribuido | `MensajeriaTests` (11), `GestorPedidosDistribuidosTests` (8) |

**Ayudantes:**
- `RedDePrueba`: JSON de las 15 rutas, grafo con alias y productos.
- `SedeDePrueba`: sede completa con `TransporteMemoria` en un `BusMemoria`. Con 2 o 3 instancias se prueba el protocolo distribuido **sin RabbitMQ**, incluyendo sedes apagadas y respuestas tardías.
- `UtilPruebas.BuscarArchivoRepositorio`: localiza `datos_ejemplo/` desde `bin/`.

**Qué no está cubierto por pruebas automáticas:** los controladores HTTP, el transporte RabbitMQ real y el frontend. Se verifican a mano (ver [sección 20](#20-compilar-ejecutar-y-depurar)).

---

## 20. Compilar, ejecutar y depurar

```powershell
# Si solo tiene un runtime más nuevo que .NET 8:
$env:DOTNET_ROLL_FORWARD = "Major"

dotnet build ConviTEC.sln
dotnet test tests/ConviTEC.Tests
dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GrafoTests"

# Una sede (RabbitMQ; si no hay broker, sigue sola)
dotnet run --project src/ConviTEC.Web -- --Sede LIB

# Sin broker
dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Http

# Las 4 sedes, cada una en su ventana
powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Transporte Http

# Con datos desechables (no toca data/)
dotnet run --project src/ConviTEC.Web -- --Sede SJO --Transporte Http --Archivos:Datos C:\temp\prueba
```

**Consejos de depuración:**
- **Probar sin tocar sus datos reales:** use `--Archivos:Datos` con una carpeta temporal, y `--Archivos:Sedes` con una copia de `sedes.json` en otros puertos. Así no choca con sedes que ya estén abiertas en 5001–5004.
- **Ver los mensajes:** panel de RabbitMQ en http://localhost:15672 (`guest`/`guest`). Cada sede tiene su cola `sede.<COD>`.
- **Ver la API cruda:** abra los GET en el navegador (`/api/entregas/plan`, `/api/catalogo`…).
- **Puntos de interrupción útiles:** `ContextoSede.Crear`, `GestorPedidosDistribuidos.RealizarPedidoInterno`, `ProcesadorMensajes.Procesar`, `CoordinadorReservasDistribuidas.AlRecibirRespuesta`, `GestorRecorridos.EntregarSiguiente`.
- **Ver qué hace la página:** herramientas del navegador (F12): pestaña *Network* para las llamadas y *Console* para los errores de JS.
- **Empezar de cero:** cierre las sedes y borre `data/<SEDE>/`.
- **Puerto ocupado:** `Stop-Process -Name ConviTEC.Web -Force` (cierra **todas** las sedes de la computadora).

---

## 21. Cómo extender el sistema

### Agregar una sede
1. `datos_ejemplo/sedes.json`: nueva entrada con código, vértice y URL (puerto nuevo).
2. `datos_ejemplo/rutas.json`: rutas que conecten su vértice.
3. (Opcional) `datos_ejemplo/<COD>/inventario.json`.
4. (Opcional, interfaz) En `estilos.css`: un bloque `body.sede-<COD>`, `--color-<COD>` y `.toldo .toldo-<COD>`.
5. Reiniciar **todas** las sedes (cada una lee `sedes.json` al arrancar).

No se toca código C#.

### Cambiar o agregar rutas
Editar `rutas.json` y reiniciar. Los nombres se reconocen con o sin tilde.

### Agregar un endpoint
1. Un método en el controlador adecuado (o uno nuevo que herede de `ControladorBase`).
2. Leer o escribir dentro de `lock (Contexto.Sede)`.
3. Si cambia datos: `Contexto.Guardar()` (o `AvisarCambioInventario` si cambia el inventario).
4. Respuesta con un DTO de `RespuestasApi.cs` (arreglos, no listas) y una conversión en `Convertidor`.

### Agregar un tipo de mensaje
1. Constante en `TiposMensaje` y DTO en `Mensajes.cs` (con arreglos).
2. Método de envío en `ProcesadorMensajes` (`mensajero.Publicar(...)`).
3. Rama `else if` en `ProcesadorMensajes.Procesar`, dentro de `lock (sedeLocal)`, disparando `EstadoCambiado` si cambia algo.
4. Prueba en `MensajeriaTests` con `SedeDePrueba`.

No hay que tocar los transportes: todos llevan el sobre `Mensaje` genérico.

### Agregar un campo a un pedido (o a otra entidad)
1. Propiedad en el modelo (`Pedido.cs`).
2. Campo en el DTO de persistencia (`PedidoDto`) y su mapeo en `AlmacenSede` (guardar **y** cargar). Si puede faltar en JSON viejos, que tenga un valor por defecto.
3. Si se muestra: campo en `RespuestasApi`, `Convertidor` y `app.js`.
4. Prueba de persistencia (sobrevive al reinicio).

### Cambiar el tiempo de espera de reservas
`TiempoEsperaMs` en `appsettings.json` o `--TiempoEsperaMs 12000`.

---

## 22. Convenciones de código

- **Idioma:** identificadores, comentarios, mensajes y documentación **en español**.
- **Nombres:** `PascalCase` para tipos y métodos, `camelCase` para variables y campos privados. Verbos para métodos (`ReservarDetalles`, `CalcularSiguienteParada`).
- **Estilo del curso** ([sección 2](#2-tecnologías-y-restricciones)): sin lambdas, LINQ, ternarios, `?.`/`??`, `!x` ni pattern matching. Siempre llaves.
- **Colecciones:** solo las de `ConviTEC.Estructuras` (o arreglos). `List<T>` únicamente en `DtosPersistencia`.
- **Validación:** los métodos públicos validan sus entradas y lanzan `ArgumentException` / `ArgumentNullException` / `InvalidOperationException` con mensajes en español, que la API devuelve tal cual.
- **Copias defensivas:** las consultas (`ObtenerPendientes`, `ObtenerTodas`…) devuelven copias.
- **JavaScript:** funciones con nombre, `var`, sin funciones flecha ni ternarios; todo texto dinámico pasa por `esc()`.
- **CSS:** colores y medidas en variables; secciones numeradas con comentarios.
- **Pruebas:** una clase por componente; los casos especiales van en clases `*CasosTests`.

---

## 23. Flujo de trabajo con Git

- `main`: versiones estables. `development`: integración. `feature/<persona>-<tema>`: trabajo individual.
- Todo entra a `development` por Pull Request revisado por otra persona; `development` entra a `main` con un PR final.
- Antes de un PR: `dotnet build` y `dotnet test` en verde.
- Commits pequeños, con mensajes en español del tipo `Área: qué cambió` (por ejemplo, `Mensajería: mensaje claro cuando una sede no responde por HTTP`).
- No se versionan: `data/`, `bin/`, `obj/` ni los archivos de trabajo interno (ver `.gitignore`).

El plan concreto de ramas del equipo está en [2_Division_de_trabajo.md, sección 8](2_Division_de_trabajo.md#8-plan-de-ramas-y-cómo-subir-todo-a-github).

---

## 24. Limitaciones conocidas y mejoras posibles

| Limitación | Por qué es así | Mejora posible |
|---|---|---|
| Sin usuarios ni autenticación | Fuera del alcance del proyecto | Inicio de sesión por sede |
| El recorrido es voraz, no óptimo | Lo pide el enunciado | Comparar con el óptimo para pocos destinos (fuerza bruta) |
| El vehículo no sale solo a las 11:00 y 15:00 | Se controla desde la página para la demostración | Un temporizador en segundo plano |
| No se puede cancelar a mano un pedido aceptado | No lo pide el enunciado | Endpoint de cancelación que devuelva las unidades |
| No se editan productos existentes (precio, nombre) | Fuera del alcance | Endpoint de edición + sincronización |
| El catálogo global es eventual | Es una copia por mensajes | Suficiente: la reserva siempre la decide la sede dueña |
| Con HTTP, los mensajes a una sede apagada se pierden | HTTP no tiene cola durable | Usar RabbitMQ (por eso es el principal) |
| `Cola.Desencolar` es O(n) | Pocos mensajes en espera | Arreglo circular |
| Cada guardado reescribe los 5 JSON completos | Datos pequeños; simplicidad | Guardar solo el archivo que cambió |
| `GenerarId` usa el tamaño del historial | Los pedidos nunca se borran | Contador persistido |
| Las fuentes vienen de Google Fonts | Diseño de la interfaz | Incluirlas en `wwwroot` para trabajar sin internet |
| Sin pruebas automáticas de controladores ni frontend | Se priorizó la lógica | `WebApplicationFactory` y pruebas de navegador |

---

## 25. Glosario técnico

| Término | Significado en este proyecto |
|---|---|
| **Sede** | Una instancia de `ConviTEC.Web` con su código (LIB, ALA, SJO, LIM) |
| **Vértice** | Lugar del grafo (por ejemplo, "Cañas", "San José (Sede)") |
| **Alias** | Otro nombre de un vértice (el código de sede) registrado desde `sedes.json` |
| **Inventario local / global** | Lo que tiene esta sede (AVL) / copia de lo que tienen todas (AVL de `ProductoGlobal`) |
| **Reserva** | Unidades apartadas (`Reservada`) mientras se decide un pedido |
| **Dos fases** | Preparar (reservar en todas) y decidir (confirmar o cancelar en todas) |
| **Respuesta tardía** | `RespuestaReserva` que llega después de cancelar el pedido; el coordinador la anula |
| **Sincronización** | `SincronizarInventario`: aviso del nuevo disponible de un producto |
| **Parada** | Destino visitado en un recorrido, con todos sus pedidos |
| **Tiempo de traslado** | Minutos acumulados del recorrido al entregar un pedido |
| **Rendimiento** | Monto del pedido ÷ tiempo de traslado |
| **Transporte** | Implementación de `ITransporteMensajes` (RabbitMQ, HTTP, memoria) |
| **Raíz de composición** | `ContextoSede`: el único lugar donde se crean y conectan todas las piezas |
| **DTO** | Clase plana para serializar (persistencia, API o mensajes) |
| **Escritura atómica** | Escribir `.tmp` y luego mover, para no dejar archivos a medias |
