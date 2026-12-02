# Guía interna del equipo ConviTEC

> **No va al repositorio final** (la carpeta `guia_equipo/` está en `.gitignore`). Sirve para estudiar el proyecto y preparar la defensa individual: en la defensa le pueden preguntar a cualquiera por cualquier parte.

## Orden de lectura recomendado

1. [01_Estructuras.md](01_Estructuras.md): las colecciones propias (la base de todo).
2. [02_Modelo.md](02_Modelo.md): las entidades (qué es un Pedido, una Venta…).
3. [03_Logica.md](03_Logica.md): las reglas de una sede (inventario, reservas, estadísticas).
4. [04_Persistencia.md](04_Persistencia.md): cómo se guarda y se carga todo.
5. [05_Grafo_y_Entregas.md](05_Grafo_y_Entregas.md): el grafo, Dijkstra y los recorridos.
6. [06_Mensajeria.md](06_Mensajeria.md): cómo se hablan las sedes y el protocolo de reservas.
7. [07_Web_API.md](07_Web_API.md): cómo arranca una sede y la API REST.
8. [08_Frontend.md](08_Frontend.md): la página web.
9. [09_Pruebas.md](09_Pruebas.md): qué prueba cada archivo de pruebas.
10. [10_Flujos_paso_a_paso.md](10_Flujos_paso_a_paso.md): qué pasa, archivo por archivo, en cada operación.
11. [11_Preguntas_de_defensa.md](11_Preguntas_de_defensa.md): preguntas probables con respuesta.

## Mapa completo de archivos

```
KFC/
├── ConviTEC.sln                    Solución: agrupa los 8 proyectos
├── README.md                       Resumen, división de trabajo, cómo ejecutar
├── INSTRUCCIONES.md                Guía completa (instalación, uso, código, API, problemas)
├── README_GRAFO_MENSAJERIA.md      Uso del grafo y de la mensajería desde código (persona B)
├── datos_ejemplo/
│   ├── rutas.json                  Las 15 rutas del enunciado (origen, destino, minutos)
│   ├── sedes.json                  Las 4 sedes: código, nombre, provincia, vértice, URL/puerto
│   └── LIB|ALA|SJO|LIM/inventario.json   Inventario inicial de cada sede
├── data/<SEDE>/*.json              Datos reales de cada sede al ejecutar (no van a Git)
├── docs/
│   ├── uml/*.puml + img/           Diagramas UML (fuente y PNG/SVG)
│   ├── capturas/                   Capturas de la interfaz
│   └── Documento_de_Diseno_ConviTEC.docx   Documento de diseño
├── scripts/iniciar_sedes.ps1       Abre las 4 sedes en ventanas separadas
├── src/
│   ├── ConviTEC.Estructuras/       ListaDinamica, Pila, Cola, TablaHash, EntradaHash, ArbolAVL, NodoAVL, MergeSort
│   ├── ConviTEC.Modelo/            Producto, Sede, Pedido, DetallePedido, Venta, ItemInventario,
│   │                               ProductoGlobal, IngresoProducto, RendimientoPedido, RecorridoEntrega
│   ├── ConviTEC.Logica/            SedeLocal, InventarioLocal, InventarioGlobal, GestorPedidos,
│   │                               RegistroVentas, Estadisticas, AsignadorProveedores
│   ├── ConviTEC.Persistencia/      ArchivoJson, AlmacenSede, AlmacenGlobal, AlmacenRecorridos,
│   │                               SemillaDatos, ConfiguracionRed, DtosPersistencia
│   ├── ConviTEC.Grafo/             (proyecto ConviTEC.Grado) Grafo, PlanificadorEntregas, GestorRecorridos
│   ├── ConviTEC.Mensajeria/        Mensajes, ITransporteMensajes, RabbitMqMensajero, TransporteHttp,
│   │                               TransporteMemoria, ProcesadorMensajes, CoordinadorReservasDistribuidas,
│   │                               GestorPedidosDistribuidos
│   └── ConviTEC.Web/               Program, appsettings.json, Servicios/, Dtos/, Controllers/, wwwroot/
└── tests/ConviTEC.Tests/           19 archivos de pruebas (164 pruebas) + 3 ayudantes
```

## Las 5 ideas que hay que poder explicar sí o sí

1. **AVL para el catálogo:** la búsqueda por código es la operación más frecuente; el AVL la garantiza en O(log n) y el recorrido en orden da el catálogo ordenado.
2. **Reservas en dos fases:** primero se reserva en todas las sedes; si todo sale bien (incluida la ruta) se confirma, y si no, se cancela en las que reservaron.
3. **Dijkstra repetido:** después de cada entrega, Dijkstra se vuelve a correr desde la nueva ubicación y se elige el destino pendiente más cercano.
4. **Paso de mensajes:** ninguna sede toca los datos de otra; todo viaja como mensaje por RabbitMQ (cola por sede).
5. **Persistencia:** cada sede guarda sus JSON después de cada cambio y reconstruye sus estructuras al arrancar.
