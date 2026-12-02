# Diagramas UML de ConviTEC

Cada diagrama tiene su fuente editable (`.puml`, PlantUML) y las imágenes generadas en `img/` (PNG para documentos, SVG para verlas con zoom).

## Diagramas de clases

| # | Diagrama | Qué muestra |
|---|---|---|
| 1 | [Vista general](img/01_vista_general.png) | Capas (proyectos), qué contiene cada una, cómo dependen entre sí y quién es responsable |
| 2 | [Estructuras](img/02_estructuras.png) | `ListaDinamica`, `Pila`, `Cola`, `TablaHash`, `ArbolAVL`, `MergeSort` |
| 3 | [Modelo](img/03_modelo.png) | Entidades: `Producto`, `Pedido`, `Venta`, `RecorridoEntrega`… |
| 4 | [Lógica](img/04_logica.png) | `SedeLocal`, inventarios, pedidos, ventas, estadísticas, asignación de proveedores |
| 5 | [Grafo y rutas](img/05_grafo_rutas.png) | `Grafo`, Dijkstra, planificador y recorridos de entrega |
| 6 | [Mensajería](img/06_mensajeria.png) | Transportes, procesador de mensajes y protocolo de reservas |
| 7 | [Mensajes](img/07_mensajes.png) | Formato JSON de cada mensaje entre sedes |
| 8 | [Persistencia](img/08_persistencia.png) | Almacenes y DTO de archivos JSON |
| 9 | [Web](img/09_web.png) | Contexto de la sede y controladores REST |

## Diagramas de apoyo (documento de diseño)

| # | Diagrama | Tipo |
|---|---|---|
| 10 | [Realizar pedido entre sedes](img/10_secuencia_pedido.png) | Secuencia |
| 11 | [Despliegue en dos computadoras](img/11_despliegue.png) | Despliegue |
| 12 | [Recorrido de entrega](img/12_actividad_recorrido.png) | Actividad |
| 13 | [Alternativas del catálogo](img/13_alternativas_catalogo.png) | Comparación de diseño |
| 14 | [Alternativas de comunicación](img/14_alternativas_comunicacion.png) | Comparación de diseño |

## Notación

- `+` público, `-` privado, `#` protegido, `~` interno; subrayado = estático.
- Rombo lleno (◆) = composición (la parte vive dentro del todo).
- Rombo vacío (◇) = agregación.
- Flecha continua = asociación (atributo que apunta a otra clase).
- Flecha punteada = dependencia (usa o crea).
- Triángulo hueco con línea punteada = implementa una interfaz; con línea continua = herencia.

## Cómo regenerar las imágenes

Necesita Java y [PlantUML](https://plantuml.com/download). Graphviz es opcional, pero mejora la distribución. Desde esta carpeta:

    java -jar plantuml.jar -charset UTF-8 -tpng -o img *.puml
    java -jar plantuml.jar -charset UTF-8 -tsvg -o img *.puml

También se puede pegar el contenido de un `.puml` en https://www.plantuml.com/plantuml para verlo o editarlo en línea.
