# ConviTEC

Proyecto 2 de CE1103 Algoritmos y Estructuras de Datos 1: inventario distribuido y sistema de pedidos entre sedes de una cadena de tiendas de conveniencia.

## División de trabajo

| Persona | Responsabilidad | Módulos principales |
|---|---|---|
| **A** (Kevin) | Estructuras de datos y lógica local | `ConviTEC.Estructuras` (lista, pila, cola, tabla hash, AVL, MergeSort), `ConviTEC.Modelo`, `ConviTEC.Logica` (inventario, pedidos, ventas, estadísticas), `ConviTEC.Persistencia` (archivos JSON) |
| **B** (Felipe) | Grafo, rutas y mensajería | `ConviTEC.Grado` (matriz de adyacencia, Dijkstra, planificador y recorridos de entrega), `ConviTEC.Mensajeria` (RabbitMQ, mensajes, protocolo de reservas entre sedes) |
| **C** (Cris) | API REST, frontend, pruebas y documentación | `ConviTEC.Web` (controladores REST y la interfaz en `wwwroot`), `tests/ConviTEC.Tests`, README |

Todos los integrantes deben poder explicar el sistema completo, porque la defensa es individual.

## Cómo funciona

- Hay **cuatro sedes** (Liberia, Alajuela, San José y Limón). Cada una es **una instancia independiente** del programa con su propio backend, su propio frontend y sus propios archivos en `data/<SEDE>/`.
- Cada sede guarda su **inventario local en un árbol AVL** (búsqueda por código en O(log n)). También guarda una **copia del inventario global**, que se actualiza con los mensajes que envían las demás sedes.
- Las sedes **solo se comunican por mensajes** (RabbitMQ, o HTTP como alternativa sin broker). Ninguna sede lee los archivos ni las estructuras de otra.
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

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download). Si solo tiene un runtime más nuevo (por ejemplo .NET 10), defina `DOTNET_ROLL_FORWARD=Major` antes de ejecutar.
- Un navegador web.
- **RabbitMQ** para la mensajería entre sedes (opcional para pruebas locales; vea la alternativa HTTP más abajo). La forma más fácil de tenerlo es Docker:

      docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

## Compilar y probar

Desde la raíz del repositorio:

    dotnet build ConviTEC.sln
    dotnet test tests/ConviTEC.Tests

Para correr solo un grupo de pruebas:

    dotnet test tests/ConviTEC.Tests --filter "FullyQualifiedName~GestorPedidosDistribuidosTests"

## Ejecutar

> **Guía rápida paso a paso (una o dos computadoras): [COMO_EJECUTAR.md](COMO_EJECUTAR.md).**

Cada sede se levanta con un comando. El puerto sale de `datos_ejemplo/sedes.json` (LIB 5001, ALA 5002, SJO 5003, LIM 5004):

    dotnet run --project src/ConviTEC.Web -- --Sede LIB
    dotnet run --project src/ConviTEC.Web -- --Sede ALA
    dotnet run --project src/ConviTEC.Web -- --Sede SJO
    dotnet run --project src/ConviTEC.Web -- --Sede LIM

Luego abra en el navegador la dirección que muestra cada consola, por ejemplo `http://127.0.0.1:5001`.

En Windows, este script abre las cuatro sedes, cada una en su propia ventana:

    powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1

**Sin RabbitMQ (pruebas en una sola computadora).** Las sedes se envían los mensajes directamente por HTTP:

    dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Http
    (o) powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Transporte Http

Si RabbitMQ no está disponible al iniciar, la sede sigue funcionando sola con su inventario local. El encabezado de la página lo indica en rojo.

**En dos computadoras** (la 1 tiene RabbitMQ; abra en su firewall el puerto 5672):

    Computadora 1:  powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes LIB,ALA -IniciarRabbit
    Computadora 2:  powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes SJO,LIM -RabbitHost <IP de la computadora 1>

Cada sede se abre en una sola computadora a la vez. El paso a paso completo está en [INSTRUCCIONES.md](INSTRUCCIONES.md#3-ejecutar-en-dos-o-más-computadoras).

Los datos de cada sede quedan en `data/<SEDE>/` (no se versionan). Si la carpeta está vacía, el inventario inicial se copia de `datos_ejemplo/<SEDE>/inventario.json`. Para empezar de cero, borre `data/<SEDE>/`.

## Estructura del repositorio

- `src/ConviTEC.Estructuras`: colecciones y algoritmos propios. No se usan colecciones nativas en la lógica.
- `src/ConviTEC.Modelo`: entidades (Producto, Sede, Pedido, Venta, RecorridoEntrega…).
- `src/ConviTEC.Logica`: reglas de una sede (inventario, pedidos, ventas, estadísticas, asignación de proveedores).
- `src/ConviTEC.Persistencia`: lectura y escritura de los JSON de cada sede.
- `src/ConviTEC.Grafo` (proyecto `ConviTEC.Grado`): grafo con matriz de adyacencia, Dijkstra y recorridos de entrega.
- `src/ConviTEC.Mensajeria`: mensajes entre sedes, transportes (RabbitMQ / HTTP / memoria) y protocolo de reservas.
- `src/ConviTEC.Web`: API REST y frontend (HTML/CSS/JS en `wwwroot`).
- `tests/ConviTEC.Tests`: pruebas unitarias e integradas (xUnit).
- `datos_ejemplo/`: `rutas.json` (grafo), `sedes.json` (sedes de la red) e inventarios iniciales.
- `scripts/`: ayuda para levantar las sedes.
- `docs/`: diagramas UML (`docs/uml`), capturas de la interfaz y documento de diseño.

La explicación detallada de la instalación, el uso, el código, la API REST y el protocolo de mensajes está en **[INSTRUCCIONES.md](INSTRUCCIONES.md)**.

## Diagrama UML de clases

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

## Ramas

- `main`: versiones estables
- `development`: integración de avances
- `feature/<nombre>`: trabajo individual; se integra a `development` mediante Pull Request
