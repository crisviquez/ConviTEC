# Guía personal de Felipe: Persona B

**Su rol:** construyó **lo distribuido**. El mapa de rutas con Dijkstra, el recorrido del vehículo y la comunicación entre las 4 sedes, incluido el protocolo de reservas en dos fases. Es la parte que hace que ConviTEC sea un sistema **distribuido** y no 4 programas sueltos.

**Sus proyectos:** `ConviTEC.Grado` (carpeta `src/ConviTEC.Grafo`), `ConviTEC.Mensajeria`, `datos_ejemplo/rutas.json`, `README_GRAFO_MENSAJERIA.md` + 52 pruebas.

**Su rama:** `feature/b-mensajes-http-y-guias` (4 commits, **uno de ellos de código**).

> Vuelva a [la guía general](2_Division_de_trabajo.md) si necesita el mapa completo del equipo.

---

## Contenido

1. [Ruta de estudio paso a paso](#1-ruta-de-estudio-paso-a-paso)
2. [Sus archivos de un vistazo](#2-sus-archivos-de-un-vistazo)
3. [Grafo.cs y Dijkstra](#3-grafocs-y-dijkstra)
4. [PlanificadorEntregas.cs](#4-planificadorentregascs)
5. [GestorRecorridos.cs](#5-gestorrecorridoscs)
6. [Mensajes y transportes](#6-mensajes-y-transportes)
7. [ProcesadorMensajes.cs](#7-procesadormensajescs)
8. [CoordinadorReservasDistribuidas.cs (dos fases)](#8-coordinadorreservasdistribuidascs-dos-fases)
9. [GestorPedidosDistribuidos.cs (el flujo completo)](#9-gestorpedidosdistribuidoscs-el-flujo-completo)
10. [rutas.json](#10-rutasjson)
11. [Sus pruebas](#11-sus-pruebas)
12. [Ejercicios prácticos](#12-ejercicios-prácticos)
13. [Preguntas de defensa de su parte](#13-preguntas-de-defensa-de-su-parte)
14. [Lo que debe saber de las partes de los demás](#14-lo-que-debe-saber-de-las-partes-de-los-demás)
15. [Subir mi rama, paso a paso](#15-subir-mi-rama-paso-a-paso)
16. [Lista final](#16-lista-final)

---

## 1. Ruta de estudio paso a paso

- [ ] **Paso 1.** Lea la [guía general](2_Division_de_trabajo.md), secciones 2 a 6.
- [ ] **Paso 2.** Abra `datos_ejemplo/rutas.json` y dibuje en papel los 13 lugares y las 15 rutas con sus minutos. **Este dibujo le sirve para toda la defensa.**
- [ ] **Paso 3.** Lea `Grafo.cs` hasta `Dijkstra` ([sección 3](#3-grafocs-y-dijkstra)).
- [ ] **Paso 4.** Haga Dijkstra **a mano** desde San José en su dibujo y compruebe: SJO → Limón = 180 min.
- [ ] **Paso 5.** Corra `dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GrafoTests"`.
- [ ] **Paso 6.** Lea `PlanificadorEntregas.cs` y `GestorRecorridos.cs`. Haga a mano el recorrido de San José a Heredia, Cartago ×2 y Turrialba (145 min).
- [ ] **Paso 7.** Corra `--filter "FullyQualifiedName~Planificador|FullyQualifiedName~GestorRecorridos"`.
- [ ] **Paso 8.** Lea `Mensajes.cs` e `ITransporteMensajes.cs`. Anote los 6 tipos de mensaje.
- [ ] **Paso 9.** Lea `RabbitMqMensajero.cs`, `TransporteHttp.cs` y `TransporteMemoria.cs`.
- [ ] **Paso 10.** Lea `ProcesadorMensajes.cs` (qué hace con cada tipo).
- [ ] **Paso 11.** Lea `CoordinadorReservasDistribuidas.cs`. Dibuje la línea de tiempo de una reserva aceptada y de una respuesta tardía.
- [ ] **Paso 12.** Lea `GestorPedidosDistribuidos.cs`: los 5 bloques numerados en los comentarios.
- [ ] **Paso 13.** Corra `--filter "FullyQualifiedName~Mensajeria|FullyQualifiedName~GestorPedidosDistribuidos"`.
- [ ] **Paso 14.** Abra `docs/uml/img/10_secuencia_pedido.png` y siga cada flecha en el código.
- [ ] **Paso 15.** Haga los [ejercicios](#12-ejercicios-prácticos).
- [ ] **Paso 16.** Responda en voz alta las [preguntas](#13-preguntas-de-defensa-de-su-parte).
- [ ] **Paso 17.** Estudie la [sección 14](#14-lo-que-debe-saber-de-las-partes-de-los-demás) y explique su parte en la sesión cruzada 2.
- [ ] **Paso 18.** Haga la corrección de código y suba su rama ([sección 15](#15-subir-mi-rama-paso-a-paso)).

---

## 2. Sus archivos de un vistazo

| Archivo | Clases | En una frase |
|---|---|---|
| `Grafo.cs` | `Grafo`, `ResultadoDijkstra`, `AristaGrafo` | Matriz de adyacencia, nombres con o sin tilde, alias de sedes y Dijkstra |
| `PlanificadorEntregas.cs` | `PlanificadorEntregas`, `ParadaEntrega`, `ResultadoPlanEntrega` | Un paso voraz (siguiente parada) y el plan completo |
| `GestorRecorridos.cs` | `GestorRecorridos` | Salidas reales del vehículo: iniciar, entregar y finalizar |
| `Mensajes.cs` | `TiposMensaje`, `Mensaje`, 6 DTO, `DetalleMensaje`, `ConversorDetalles` | Qué viaja entre sedes |
| `ITransporteMensajes.cs` | interfaz | Lo único que la lógica necesita del medio |
| `RabbitMqMensajero.cs` | `RabbitMqMensajero` | Transporte principal (broker) |
| `TransporteHttp.cs` | `TransporteHttp`, `SedeNoDisponibleException` | Alternativa sin broker (POST directo) |
| `TransporteMemoria.cs` | `TransporteMemoria`, `BusMemoria` | Transporte de las pruebas |
| `ProcesadorMensajes.cs` | `ProcesadorMensajes` | Traduce mensajes en operaciones sobre la sede |
| `CoordinadorReservasDistribuidas.cs` | coordinador + `EstadoReservaDistribuida` + `ResultadoReservaDistribuida` | Reserva en dos fases con tiempo de espera |
| `GestorPedidosDistribuidos.cs` | `GestorPedidosDistribuidos`, `ResultadoPedido` | El flujo completo de "Enviar pedido" |

Diagramas: `docs/uml/img/05_grafo_rutas.png`, `06_mensajeria.png`, `07_mensajes.png`, `10_secuencia_pedido.png`, `12_actividad_recorrido.png`, `14_alternativas_comunicacion.png`.

> **Nombre raro:** la carpeta es `src/ConviTEC.Grafo`, pero el proyecto y el namespace son `ConviTEC.Grado`. Si se llamara `ConviTEC.Grafo`, el namespace chocaría con la clase `Grafo`.

---

## 3. Grafo.cs y Dijkstra

### 3.1 Qué guarda `Grafo`

| Campo | Qué es |
|---|---|
| `vertices : ListaDinamica<string>` | Nombres de los lugares; **la posición es su número** |
| `indices : TablaHash<int>` | Nombre **normalizado** → número |
| `alias : TablaHash<string>` | Otros nombres: "LIB" → "Liberia (Sede)" (de `sedes.json`) |
| `matriz : int[,]` | **Matriz de adyacencia**: `matriz[i, j]` = minutos; **0 = no hay ruta** |

### 3.2 Métodos

| Método | Qué hace |
|---|---|
| `Normalizar(texto)` (privado) | Quita tildes (descompone el texto Unicode y borra las marcas), espacios y pasa a mayúsculas: "Cañas" → "CANAS" |
| `AgregarVertice(nombre)` | Si no existe, le da el siguiente número. `AsegurarCapacidad` **duplica** la matriz si hace falta |
| `AgregarArista(origen, destino, minutos)` | Valida minutos > 0 y que no sea un lazo (a ≠ b). Escribe `matriz[i,j]` **y** `matriz[j,i]` (**no dirigido**). Si existía, reemplaza |
| `BuscarIndice(nombre)` | Busca en `indices` y, si no está, en `alias`; `-1` si no existe |
| `ObtenerIndice(nombre)` | Igual, pero lanza error si no existe |
| `ContieneVertice(nombre)` | `BuscarIndice >= 0` |
| `ObtenerNombreOficial(nombre)` | "canas" → "Cañas" (como está en el JSON) |
| `RegistrarAlias(alias, vertice)` | Por ejemplo `RegistrarAlias("LIB", "Liberia (Sede)")` |
| `ObtenerPeso(a, b)` | Minutos directos entre dos lugares (0 si no hay ruta) |
| `ObtenerVertices()`, `ObtenerVertice(i)` | Lista de lugares |
| `ObtenerAristas()` | Recorre solo la **mitad superior** (j > i) para no repetir; lo usa la página para dibujar |
| `CargarDesdeJson(ruta)` / `CargarDesdeTexto(json)` | Lee los `RutaDto` y llama a `AgregarArista`. JSON inválido → `InvalidDataException` |
| **`Dijkstra(origen)`** | Ver abajo |

### 3.3 Dijkstra, el código real

```csharp
for (int i = 0; i < n; i++)
{
    distancias[i] = int.MaxValue;   // "infinito"
    anteriores[i] = -1;
    visitados[i] = false;
}
distancias[inicio] = 0;

for (int paso = 0; paso < n; paso++)
{
    // 1. Elegir el NO visitado con menor distancia (búsqueda lineal)
    int actual = -1;
    int menor = int.MaxValue;
    for (int i = 0; i < n; i++)
    {
        if (visitados[i] == false && distancias[i] < menor) { menor = distancias[i]; actual = i; }
    }
    if (actual < 0) { break; }          // lo que queda es inalcanzable
    visitados[actual] = true;

    // 2. Relajar las aristas del actual
    for (int vecino = 0; vecino < n; vecino++)
    {
        int peso = matriz[actual, vecino];
        if (visitados[vecino] == false && peso > 0)
        {
            int alternativa = distancias[actual] + peso;
            if (alternativa < distancias[vecino])
            {
                distancias[vecino] = alternativa;
                anteriores[vecino] = actual;
            }
        }
    }
}
```

- **Complejidad: O(V²).** Hay V pasos y en cada uno se busca el mínimo en O(V) y se revisan V vecinos. Con 13 lugares es instantáneo; una cola de prioridad (O((V+E) log V)) no vale la pena.
- **Inalcanzable:** si un lugar sigue en `int.MaxValue`, no hay camino. Así se detecta **Guanacaste aislado** (Liberia–Cañas).
- **Por qué funciona:** todos los pesos son positivos. Cuando un vértice se marca visitado, su distancia ya no puede mejorar.

### 3.4 `ResultadoDijkstra`

| Método | Qué hace |
|---|---|
| `ObtenerDistancia(destino)` | Minutos; `-1` si no existe o es inalcanzable |
| `EsAlcanzable(destino)` | `true/false` |
| `ObtenerCamino(destino)` | Sigue `anteriores[]` del destino al origen metiendo cada lugar en una **Pila** (de Kevin); al sacarlos salen **origen → destino** |

### 3.5 Resultados que debe saberse (están probados)

| Desde → hasta | Minutos | Camino |
|---|---|---|
| LIB → Cañas | 65 | directo |
| SJO → Heredia | 20 | directo |
| SJO → Limón | **180** | Cartago → Paraíso → Turrialba → Limón (45 + 15 + 45 + 75). Por Guápiles serían 190 |
| ALA → Limón | 215 | — |
| LIB → San José | **inalcanzable** | otro componente del grafo |

---

## 4. PlanificadorEntregas.cs

| Método | Qué hace |
|---|---|
| **`CalcularSiguienteParada(ubicacionActual, pendientes)`** | **Un paso** del algoritmo del enunciado: 1) `Dijkstra(ubicacionActual)`; 2) para cada pedido pendiente mira la distancia a su destino y elige la **menor**; 3) arma la `ParadaEntrega` (destino, minutos, camino) y **agrupa todos los pedidos con ese mismo destino** (compara por número de vértice: "Cartago" = "cartago"); 4) devuelve null si nada es alcanzable |
| **`Planificar(sedeOrigen, pendientes)`** | Repite el paso anterior sobre una **copia** de la lista: quita los entregados, mueve la ubicación y acumula `TiempoTotal` y `MinutosAcumulados` de cada parada. Lo que sobra queda en `PedidosInalcanzables`. **No modifica nada**: es la vista previa del "Plan completo" de la página |

**Es voraz:** elige el más cercano en cada paso y recalcula desde ahí. No garantiza el recorrido más corto posible (eso sería el problema del viajante, NP-difícil), pero es exactamente lo que pide el enunciado.

---

## 5. GestorRecorridos.cs

Las **salidas reales** del vehículo (el planificador solo calcula; el gestor cambia cosas).

| Miembro | Qué hace |
|---|---|
| `SalidaManana = "11:00"`, `SalidaTarde = "15:00"` | Constantes |
| `ProximaSalida(ahora)` | Antes de las 11 → "11:00"; antes de las 15 → "15:00"; después → "11:00 (mañana)" |
| `IniciarRecorrido(ahora)` | Error si ya hay uno en curso ("Ya hay un recorrido en curso…") o si no hay pendientes. Crea `RecorridoEntrega` (id `SJO-R001`) en la ubicación de la sede |
| `CalcularSiguiente()` | `CalcularSiguienteParada` desde la ubicación actual del vehículo |
| **`EntregarSiguiente(ahora)`** | 1) calcula la parada; 2) acumulado = tiempo total + minutos del tramo; 3) por cada pedido: `sede.EntregarPedido(id, acumulado)` (de Kevin: lo marca entregado y **registra las ventas**); 4) guarda la `ParadaRealizada`; 5) mueve el vehículo; 6) si ya no queda nada alcanzable, **finaliza** |
| `FinalizarRecorrido(ahora)` | Termina aunque queden pedidos (quedan para la próxima salida) |
| `PlanCompleto()` | `Planificar` desde la ubicación actual |
| `RecorridoActual`, `ObtenerRecorridos()` | El recorrido en curso (o null) y el historial |

**Ejemplo para la defensa:** San José con pedidos a Heredia, Cartago ×2 y Turrialba:

```
San José ──20──► Heredia ──65──► Cartago (2 pedidos) ──60──► Turrialba
acumulado:   20            85                      145
```

El `TiempoTraslado` de cada pedido es el **acumulado** al llegar (20, 85, 85, 145), y con él Kevin calcula el rendimiento.

---

## 6. Mensajes y transportes

### 6.1 `Mensajes.cs`

| Tipo (`TiposMensaje`) | Lo envía | Contenido | Qué provoca |
|---|---|---|---|
| `SolicitarReserva` | La sede que hace el pedido | idPedido + detalles | La otra sede intenta reservar (todo o nada) |
| `RespuestaReserva` | La sede proveedora | aceptada sí/no + motivo + detalles | El coordinador la anota |
| `ConfirmarReserva` | La sede del pedido | idPedido + detalles | La proveedora descuenta lo reservado |
| `CancelarReserva` | La sede del pedido | idPedido + detalles | La proveedora libera lo reservado |
| `SincronizarInventario` | Cualquiera, tras un cambio | producto + disponible | Las demás actualizan su `InventarioGlobal` |
| `SolicitarSincronizacion` | Una sede al arrancar | — | Le responden con todo su inventario |

- `Mensaje` es el **sobre**: `Tipo`, `CodigoSedeEmisor` y `Contenido` (el JSON del mensaje concreto).
- Los DTO usan **arreglos** (`DetalleMensaje[]`), no `List<T>`.
- `ConversorDetalles.A_Mensajes` (ListaDinamica → arreglo) y `A_Detalles` (arreglo → ListaDinamica).

### 6.2 `ITransporteMensajes.cs`

```
Publicar<T>(tipo, contenido, codigoSedeDestino)
IniciarConsumidor(alRecibir)
CodigoSede, Descripcion, EstaConectado
```

**Por qué una interfaz:** la lógica (procesador, coordinador, gestor) **no sabe** si debajo hay RabbitMQ, HTTP o memoria. Se elige por configuración (`--Transporte`), y las pruebas usan memoria sin instalar nada.

### 6.3 `RabbitMqMensajero.cs` (el principal)

- **Constructor:** conecta al broker (host, usuario, contraseña; por defecto `guest`).
- **`Publicar`:**
  - declara el exchange **directo** `convitec.sedes` y la cola **durable** de la sede destino (`sede.SJO`); así, si esa sede aún no arrancó, el mensaje **la espera**;
  - publica como **persistente** con la clave de esa sede.
- **`IniciarConsumidor`:**
  - declara y enlaza la cola propia;
  - **`BasicQos(1)`** = un mensaje a la vez;
  - por cada mensaje llama a `AlLlegarMensaje` (un método con nombre, porque las lambdas están prohibidas), que deserializa, procesa y hace **`BasicAck`**;
  - si hay error, **`BasicNack` sin reencolar**, para que un mensaje dañado no se repita para siempre.

### 6.4 `TransporteHttp.cs` (alternativa sin broker)

- **`Publicar`:**
  - POST a `<url de la sede>/api/mensajes` (las URL salen de `sedes.json`);
  - si la sede falla, se anota en `sedesCaidas`, y durante 15 s se falla de inmediato con `SedeNoDisponibleException` (en Windows, conectar a un puerto cerrado tarda ~2 s y atrasaría las reservas).
- **`Recibir(mensaje)`:** lo llama el `MensajesController` de Cris. Mete el mensaje en una **`Cola`** (de Kevin) y despierta al hilo con `Monitor.Pulse`.
- **`ProcesarCola()`:** un hilo que espera (`Monitor.Wait`) y procesa **de uno en uno y en orden**.

### 6.5 `TransporteMemoria.cs` (pruebas)

- `BusMemoria` conecta varias sedes en el mismo proceso. Los mensajes **se serializan a JSON igual que en la red**.
- `Apagar()` / `Encender()` simulan una sede caída (sus mensajes se pierden).

---

## 7. ProcesadorMensajes.cs

Traduce mensajes en operaciones sobre la sede, **siempre dentro de `lock (sedeLocal)`**.

**Enviar:**

| Método | Qué hace |
|---|---|
| `SolicitarReserva` / `ConfirmarReserva` / `CancelarReserva` | Arman el DTO y publican a una sede |
| `AnunciarInicio()` | Al arrancar: manda su inventario completo a todas y les pide el suyo |
| `PublicarInventarioCompleto(destino)` | Un `SincronizarInventario` por producto |
| `SincronizarProductos(codigos)` / `SincronizarDetalles(detalles)` | Actualiza la copia global propia y avisa el nuevo disponible a **todas las demás** (lista de `EstablecerSedesRed`, que sale de `sedes.json`) |
| `Iniciar()` | Empieza a consumir mensajes |

**Recibir, `Procesar(mensaje)`** (una cadena de `if / else if`, porque el `switch` de expresión no está permitido):

| Llega | Hace |
|---|---|
| `SincronizarInventario` | `inventarioGlobal.ActualizarExistencia` (ignora los que hablan de sí misma) |
| `SolicitarSincronizacion` | `PublicarInventarioCompleto(quienPidio)` |
| `SolicitarReserva` | `sedeLocal.ReservarDetalles` → **primero** responde `RespuestaReserva` (quien pidió está esperando) y **después** sincroniza |
| `RespuestaReserva` | Dispara el evento `RespuestaReservaRecibida` (lo escucha el coordinador) |
| `ConfirmarReserva` | `ConfirmarDetalles` + sincronizar |
| `CancelarReserva` | `LiberarDetalles` + sincronizar |

Después de cada cambio dispara `EstadoCambiado`, y la web de Cris guarda los JSON.

---

## 8. CoordinadorReservasDistribuidas.cs (dos fases)

| Método | Qué hace |
|---|---|
| `Iniciar(idPedido, solicitudes)` | Guarda un `EstadoReservaDistribuida` en una **TablaHash** y envía `SolicitarReserva` a cada sede. Si ni siquiera se puede enviar, **cuenta como rechazo** de esa sede |
| `AlRecibirRespuesta(r)` (privado) | Anota la sede como aceptada o rechazada (ignora duplicados). Cuando respondieron todas, **despierta** a quien espera (`ManualResetEventSlim.Set`). **Si la respuesta llega tarde** (pedido ya cancelado o desconocido) y era una aceptación → le envía `CancelarReserva` |
| `EsperarRespuestas(id, milisegundos)` | Espera hasta que respondan todas o pase el tiempo (8000 ms por defecto). Devuelve `TodasAceptadas`, `TiempoAgotado` y `Motivo` |
| `Confirmar(id)` | `ConfirmarReserva` a las que aceptaron |
| `Cancelar(id, motivo)` | `CancelarReserva` **solo a las que aceptaron**. Nunca a las que no reservaron: se liberarían unidades de **otros** pedidos |

**Las dos fases:**

```
FASE 1: preparar                         FASE 2: decidir
LIB ──SolicitarReserva──► SJO            si todas aceptaron y hay ruta:
LIB ◄──RespuestaReserva── SJO (ok)          LIB ──ConfirmarReserva──► SJO
                                         si no:
                                            LIB ──CancelarReserva───► SJO
```

**Respuesta tardía:** LIB espera 8 s, no llega nada y cancela. Luego SJO responde "acepté". LIB ve que ese pedido ya no está esperando y le envía `CancelarReserva`, así que **no quedan reservas huérfanas**.

---

## 9. GestorPedidosDistribuidos.cs (el flujo completo)

`RealizarPedido(destino, productos)` corre dentro de `lock (candadoPedidos)`, así que los pedidos de una sede van **de uno en uno**. Sigue 5 bloques (están numerados en los comentarios del código):

| Bloque | Qué hace | Si falla |
|---|---|---|
| **1. Validar** | Destino no vacío, existe en el grafo, la sede tiene vértice válido | Respuesta de error, sin pedido |
| **2. Asignar** | `NormalizarSolicitud` (Kevin) → crea el `Pedido` con id → `Asignar` | Si no alcanza en toda la red: pedido **Cancelado** con motivo, sin reservar nada |
| **3a. Reserva local** | `ReservarDetalles` de lo que aporta esta sede | Cancelado: "El inventario local cambió…" |
| **3b. Reservas remotas** | `coordinador.Iniciar` + `EsperarRespuestas` | Motivo: "No se pudo reservar en todas las sedes…" (o "la mensajería no está disponible") |
| **4. Ruta** | `grafo.Dijkstra(ubicacionSede).EsAlcanzable(destino)` | Motivo: "No existe una ruta desde … hasta …" |
| **5. Decidir** | Si hubo motivo: `RegistrarPedidoCancelado` (libera lo local) + `coordinador.Cancelar` + sincronizar. Si no: `AceptarPedido` (confirma lo local, queda **Pendiente**) + `coordinador.Confirmar` + sincronizar | — |

**Detalle de concurrencia:** se usa `lock (sedeLocal)` en bloques **cortos**. Mientras se esperan las respuestas remotas (hasta 8 s) **no** se retiene el candado; así la sede puede seguir atendiendo reservas que le piden otras sedes al mismo tiempo.

---

## 10. rutas.json

`datos_ejemplo/rutas.json`: 13 lugares y 15 rutas del enunciado. Cada ruta es `{ "Origen": "Liberia (Sede)", "Destino": "Cañas", "Ruta": "R01", "Tiempo": 65 }` (`Ruta` es el identificador y `Tiempo`, los minutos). **Nada de esto está escrito en el código**: si en la defensa cambian las rutas, se edita este archivo y se reinicia.

---

## 11. Sus pruebas

```powershell
dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GrafoTests|FullyQualifiedName~Planificador|FullyQualifiedName~GestorRecorridos|FullyQualifiedName~MensajeriaTests|FullyQualifiedName~GestorPedidosDistribuidos"
```

| Archivo | Pruebas | Qué demuestra |
|---|---|---|
| `GrafoTests` | 17 | Tabla del enunciado (13 lugares, 15 rutas), distancias y caminos, Guanacaste aislado, tildes, alias, rutas inválidas, JSON inválido |
| `PlanificadorEntregasTests` | 8 | Orden voraz desde SJO: Heredia → Cartago → Limón = 220 min; consolidación; inalcanzables |
| `GestorRecorridosTests` | 8 | Recorrido completo, ventas registradas, rendimiento, errores, salidas 11:00 y 15:00 |
| `MensajeriaTests` | 11 | Sincronización al arrancar; reserva aceptada, confirmada, cancelada y rechazada; sede apagada (tiempo agotado); respuesta tardía que se cancela sola |
| `GestorPedidosDistribuidosTests` | 8 | Pedido local; entre sedes (bajan ambos inventarios); sin ruta (todo se libera); sin unidades; proveedor que rechaza; entradas inválidas; ids sin repetir |
| `RedDePrueba.cs` | — | JSON de las 15 rutas, grafo con alias y productos de prueba |
| `SedeDePrueba.cs` | — | Una sede completa conectada a un `BusMemoria`. Con 2 o 3 se simula la red **sin RabbitMQ** |

---

## 12. Ejercicios prácticos

Use una rama de práctica que **no va a subir**: `git switch -c practica-felipe`. Al terminar: `git switch development` y `git branch -D practica-felipe`.

- [ ] **Dijkstra a mano.** Desde Alajuela, llene en papel la tabla `distancias` paso a paso. Compruebe ALA → Limón = 215.
- [ ] **Romper Dijkstra.** Cambie `if (alternativa < distancias[vecino])` por `if (alternativa > distancias[vecino])` y corra `GrafoTests`: ¿qué pruebas fallan? Deshágalo.
- [ ] **Conectar Guanacaste.** En una copia de `rutas.json`, agregue `Cañas – Puntarenas 90`. Arranque Liberia con `--Archivos:Rutas <copia>` y vea que Cartago ya es alcanzable.
- [ ] **Ver los mensajes en RabbitMQ.** Con Docker, abra http://localhost:15672 (`guest`/`guest`). Apague SJO, haga un pedido de leche desde LIB y vea el mensaje esperando en la cola `sede.SJO`.
- [ ] **Respuesta tardía.** En `MensajeriaTests`, encuentre la prueba de la respuesta tardía y explique línea por línea qué simula `Apagar()`.
- [ ] **Recorrido en la página.** Haga 3 pedidos desde San José y pulse **Simular recorrido**. Compare el orden con lo que dice `CalcularSiguienteParada`.

---

## 13. Preguntas de defensa de su parte

**1. ¿Por qué matriz de adyacencia?**
La pide el enunciado. Con pocos lugares es simple, y saber si hay ruta entre i y j cuesta O(1). Una lista de adyacencia ahorraría memoria en grafos grandes y dispersos.

**2. ¿Cómo representan "no hay ruta"?**
Con 0. Es seguro porque al cargar se valida que todos los minutos sean > 0.

**3. ¿El grafo es dirigido?**
No: `AgregarArista` escribe `[i,j]` y `[j,i]`.

**4. Complejidad de su Dijkstra.**
O(V²): V pasos, y en cada uno una búsqueda lineal del mínimo y una revisión de V vecinos.

**5. ¿Por qué no una cola de prioridad?**
Con 13 vértices O(V²) es instantáneo, y el código es más simple de verificar.

**6. ¿Cómo detectan Guanacaste aislado?**
La distancia queda en `int.MaxValue`, así que `EsAlcanzable` devuelve false. El pedido se cancela con el motivo de la ruta.

**7. ¿Cómo reconstruyen el camino?**
Con `anteriores[]`, del destino al origen, metiendo los lugares en una Pila para invertirlos.

**8. ¿Cómo reconocen "Cañas" y "canas" como el mismo lugar?**
`Normalizar` quita tildes y espacios y pasa a mayúsculas antes de buscar en la tabla hash.

**9. ¿De dónde salen "LIB", "SJO" como nombres de lugares?**
De `sedes.json`: `ContextoSede` llama a `RegistrarAlias` con el código y el vértice de cada sede. No hay ciudades en el código.

**10. ¿El recorrido es óptimo?**
No: es voraz (el más cercano en cada paso), como pide el enunciado. El óptimo sería el problema del viajante.

**11. ¿Qué pasa si hay dos pedidos al mismo destino?**
`CalcularSiguienteParada` los agrupa en la misma parada y se entregan juntos.

**12. ¿Qué es el tiempo de traslado?**
Los minutos acumulados del recorrido al llegar al destino del pedido.

**13. ¿Por qué RabbitMQ y no HTTP directo?**
Colas durables (el mensaje espera si la sede está apagada), cada sede solo conoce el broker y escala mejor. HTTP quedó como alternativa para pruebas (documento de diseño: 4,55 contra 3,45).

**14. ¿Qué hace `BasicQos(1)`?**
Que la sede reciba un mensaje a la vez: dos reservas no se procesan al mismo tiempo.

**15. ¿Qué pasa si dos sedes piden el último café a la vez?**
La proveedora atiende un mensaje a la vez y dentro de `lock`. La segunda reserva ve que no hay disponible y se rechaza; esa sede cancela su pedido.

**16. ¿Qué es el commit en dos fases?**
Fase 1: todas reservan y responden. Fase 2: si todas aceptaron (y hay ruta) se confirma; si no, se cancela a las que reservaron.

**17. ¿Qué pasa si una sede no responde?**
Se espera hasta 8 s; luego se cancela todo. Si después llega su "acepté", el coordinador le envía `CancelarReserva`.

**18. ¿Por qué `Cancelar` solo avisa a las que aceptaron?**
Si avisara a una que rechazó, esta liberaría unidades que no reservó para este pedido (podrían ser de otro).

**19. ¿Por qué el procesador responde la reserva antes de sincronizar?**
Porque la otra sede está esperando con un límite de tiempo; la sincronización puede ir después.

**20. ¿Por qué no retener el `lock` mientras se espera?**
La sede quedaría bloqueada 8 s sin poder atender reservas de otras sedes. Si dos sedes se pidieran algo mutuamente, se trabarían entre sí (interbloqueo).

**21. ¿Para qué la interfaz `ITransporteMensajes`?**
Para cambiar el medio (RabbitMQ, HTTP, memoria) sin tocar la lógica, y probar sin broker.

**22. ¿Una sede puede leer el inventario de otra?**
No. Solo recibe mensajes `SincronizarInventario` y guarda una copia.

---

## 14. Lo que debe saber de las partes de los demás

### De Kevin (estructuras, lógica y persistencia)
- **AVL** para el inventario por código: O(log n) garantizado con rotaciones (4 casos: II, ID, DD, DI). BST normal se degenera si los códigos llegan ordenados.
- **TablaHash** con encadenamiento, 16 cubetas, hash × 31.
- **ListaDinamica** duplica su arreglo: O(1) amortizado. **Pila** (la usa su `ObtenerCamino`) y **Cola** (la usa su `TransporteHttp`).
- **MergeSort**: O(n log n) y estable; ordena peores pedidos y proveedores.
- **`Disponible = Cantidad − Reservada`**. `ReservarDetalles` es todo o nada. `ConfirmarReserva` baja `Cantidad`.
- **AsignadorProveedores:** primero la sede local, luego las otras de mayor a menor disponible.
- **Persistencia:** JSON por sede, escritura con `.tmp` y reconstrucción de estructuras al arrancar.

### De Cris (web, interfaz y documentación)
- `ContextoSede.Crear` arma la sede y crea **su** transporte según `--Transporte` (RabbitMQ, Http o Ninguno), `ProcesadorMensajes` y coordinador. Si RabbitMQ no conecta, la sede sigue sola.
- `MensajesController` recibe los POST de `TransporteHttp` (`/api/mensajes`).
- `PedidosController` llama a su `RealizarPedido` y **siempre** responde 200 con `aceptado` y el mensaje.
- La página dibuja **su** grafo con `/api/rutas/grafo`, resalta el camino de la siguiente parada y anima el camión (1 min = 1 s) llamando a su `EntregarSiguiente`.
- Cada sede tiene su color: clase `sede-XXX` en `<body>` y variables CSS.

---

## 15. Subir mi rama, paso a paso

**Qué va a subir:**

| Commit | Archivo | Mensaje |
|---|---|---|
| 1 | `src/ConviTEC.Mensajeria/TransporteHttp.cs` | `Mensajería: mensaje claro cuando una sede no responde por HTTP` |
| 2 | `guia_equipo/05_Grafo_y_Entregas.md` | `Docs: guía del grafo, Dijkstra y recorridos` |
| 3 | `guia_equipo/06_Mensajeria.md` | `Docs: guía de la mensajería y reservas en dos fases` |
| 4 | `guias/2B_Persona_B_Felipe.md` | `Docs: guía de estudio de la persona B` |

**El cambio de código (commit 1):** cuando una sede está apagada y se usa HTTP, el historial muestra este error repetido y en inglés:

> No se pudo contactar a la sede SJO: No se pudo contactar a la sede SJO: An error occurred while sending the request.

Esto pasa porque `TransporteHttp` arma el texto "No se pudo contactar…" y el coordinador **vuelve** a agregarlo, con el mensaje en inglés de .NET al final. La corrección deja un solo texto claro.

**Antes de empezar:**
- [ ] Cris ya creó la rama `development` en GitHub.
- [ ] Ya recibió de Cris un `.zip` con los 3 archivos `.md`.
- [ ] Tiene instalado el SDK de .NET 8 (para correr las pruebas).

### Paso 1. Repositorio al día
```powershell
cd ruta\a\KFC          # o: git clone https://github.com/crisviquez/KFC.git ; cd KFC
git status             # no debe haber cambios suyos pendientes
git config user.name   # debe ser su nombre de GitHub
git config user.email  # debe ser el correo de su cuenta de GitHub
```

### Paso 2. Crear su rama desde `development`
```powershell
git fetch origin
git switch development
git pull
git switch -c feature/b-mensajes-http-y-guias
```

### Paso 3. Hacer la corrección de código
- [ ] Abra `src/ConviTEC.Mensajeria/TransporteHttp.cs` y busque (Ctrl+F) `No se pudo contactar a la sede`. Está cerca de la línea 114, dentro de `catch (HttpRequestException ex)`.
- [ ] **Antes:**
  ```csharp
  throw new InvalidOperationException("No se pudo contactar a la sede " + codigoSedeDestino + ": " + ex.Message, ex);
  ```
- [ ] **Después:**
  ```csharp
  throw new InvalidOperationException("La sede " + codigoSedeDestino + " está apagada o no se puede alcanzar por la red.", ex);
  ```
  (Se sigue pasando `ex` como excepción interna: el detalle técnico no se pierde para depurar.)
- [ ] Compile y corra **todas** las pruebas:
  ```powershell
  $env:DOTNET_ROLL_FORWARD = "Major"     # solo si su .NET es más nuevo que 8
  dotnet build ConviTEC.sln
  dotnet test tests/ConviTEC.Tests
  ```
  Debe decir **`Passed: 164`**. Si algo falla, **no siga**: revise que solo cambió esa línea (`git diff`).
- [ ] (Opcional, para verlo funcionar) Abra LIB y ALA con `-Transporte Http`, **sin** abrir SJO, y pida leche desde LIB. El historial debe decir: *"No se pudo contactar a la sede SJO: La sede SJO está apagada o no se puede alcanzar por la red."*
- [ ] Commit:
  ```powershell
  git diff                                   # revise que solo cambió esa línea
  git add src/ConviTEC.Mensajeria/TransporteHttp.cs
  git commit -m "Mensajería: mensaje claro cuando una sede no responde por HTTP"
  ```

### Paso 4. Copiar y subir las guías
- [ ] Descomprima el `.zip` de Cris dentro de `KFC`:
  ```
  KFC/guia_equipo/05_Grafo_y_Entregas.md
  KFC/guia_equipo/06_Mensajeria.md
  KFC/guias/2B_Persona_B_Felipe.md
  ```
- [ ] Un commit por archivo (**nunca** `git add .`):
  ```powershell
  git add guia_equipo/05_Grafo_y_Entregas.md
  git commit -m "Docs: guía del grafo, Dijkstra y recorridos"

  git add guia_equipo/06_Mensajeria.md
  git commit -m "Docs: guía de la mensajería y reservas en dos fases"

  git add guias/2B_Persona_B_Felipe.md
  git commit -m "Docs: guía de estudio de la persona B"
  ```
- [ ] `git log --oneline -4` debe mostrar los 4 commits.

### Paso 5. Subir y abrir el Pull Request
```powershell
git push -u origin feature/b-mensajes-http-y-guias
```
- [ ] En GitHub pulse **"Compare & pull request"**.
- [ ] **Cambie `base: main` por `base: development`.**
- [ ] Título: `Mensaje de error de TransporteHttp y guías de la persona B`.
- [ ] Descripción (cópiela):
  ```
  - Corrige el mensaje repetido y en inglés cuando una sede no responde por HTTP.
    Antes: "No se pudo contactar a la sede SJO: No se pudo contactar a la sede SJO: An error occurred…"
    Ahora: "No se pudo contactar a la sede SJO: La sede SJO está apagada o no se puede alcanzar por la red."
  - Pruebas: 164 de 164 pasan.
  - Agrega guia_equipo/05, 06 y la guía de estudio de la persona B.
  ```
- [ ] **Reviewers:** Kevin. Pulse **Create pull request**.

### Paso 6. Después de la aprobación
- [ ] **Merge pull request** → **Confirm merge** → **Delete branch**.
- [ ] En su computadora:
  ```powershell
  git switch development
  git pull
  git branch -d feature/b-mensajes-http-y-guias
  ```

### Sin terminal (solo para las guías)
Las guías también se pueden subir desde la página: elija la rama `development`, cree la rama `feature/b-mensajes-http-y-guias` en el botón de ramas y use **Add file → Create new file** con el nombre `guia_equipo/05_Grafo_y_Entregas.md`, etc., un commit por archivo.
**El cambio de código hágalo con la terminal**, porque hay que correr las pruebas antes de subirlo.

### Si algo sale mal

| Problema | Solución |
|---|---|
| `dotnet` no se reconoce | Instale el .NET 8 SDK y abra una terminal nueva |
| "You must install or update .NET" | `$env:DOTNET_ROLL_FORWARD = "Major"` |
| Las pruebas fallan después del cambio | `git diff`: debe cambiar **solo** el texto. `git checkout -- src/ConviTEC.Mensajeria/TransporteHttp.cs` lo deshace |
| `rejected … (fetch first)` | `git pull --rebase` y vuelva a hacer push |
| El PR apunta a `main` | Edite el PR: botón **Edit** junto al título → cambie la base a `development` |

---

## 16. Lista final

- [ ] Hice los 18 pasos de la [ruta de estudio](#1-ruta-de-estudio-paso-a-paso).
- [ ] Hago Dijkstra a mano desde cualquier sede.
- [ ] Explico las dos fases y la respuesta tardía con un dibujo.
- [ ] Respondo las 22 preguntas de la [sección 13](#13-preguntas-de-defensa-de-su-parte).
- [ ] Sé lo básico de Kevin y Cris ([sección 14](#14-lo-que-debe-saber-de-las-partes-de-los-demás)).
- [ ] Mi PR (con el cambio de código y las 164 pruebas pasando) está unido a `development`.
