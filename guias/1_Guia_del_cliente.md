# Guía de uso de ConviTEC

Esta guía es para quienes trabajan en una tienda ConviTEC y usan el sistema todos los días: dependientes, encargados de sede y administración. No hace falta saber nada de programación.

---

## Contenido

1. [Qué es ConviTEC y para qué sirve](#1-qué-es-convitec-y-para-qué-sirve)
2. [Ideas básicas antes de empezar](#2-ideas-básicas-antes-de-empezar)
3. [Cómo abrir el sistema](#3-cómo-abrir-el-sistema)
4. [La pantalla: encabezado y pestañas](#4-la-pantalla-encabezado-y-pestañas)
5. [Pestaña por pestaña](#5-pestaña-por-pestaña)
6. [Tareas del día a día, paso a paso](#6-tareas-del-día-a-día-paso-a-paso)
7. [Qué significa cada estado y cada mensaje](#7-qué-significa-cada-estado-y-cada-mensaje)
8. [Preguntas frecuentes](#8-preguntas-frecuentes)
9. [Lo que el sistema no hace](#9-lo-que-el-sistema-no-hace)
10. [Glosario](#10-glosario)

---

## 1. Qué es ConviTEC y para qué sirve

ConviTEC es una cadena de tiendas de conveniencia con **cuatro sedes** en Costa Rica:

| Sede | Código | Dirección de la página | Color de la página |
|---|---|---|---|
| Liberia | LIB | http://127.0.0.1:5001 | Terracota (atardecer guanacasteco) |
| Alajuela | ALA | http://127.0.0.1:5002 | Verde hoja y amarillo mango |
| San José | SJO | http://127.0.0.1:5003 | Azul profundo |
| Limón | LIM | http://127.0.0.1:5004 | Turquesa caribeño |

Cada sede tiene **su propia página** y su propio inventario. Las cuatro páginas funcionan igual; solo cambia el color, para que siempre sepa en qué sede está trabajando.

Con el sistema, cada sede puede:

- **Hacer pedidos** para entregar a clientes en distintos lugares del país. Si a la sede no le alcanzan los productos, el sistema **los pide solo a las otras sedes**.
- **Organizar las entregas.** El vehículo de la sede sale a las 11:00 y a las 15:00, y el sistema decide **en qué orden visitar los destinos** para tardar lo menos posible.
- **Llevar el inventario:** recibir mercadería, registrar productos nuevos y ver cuántas unidades hay.
- **Vender en el mostrador** y llevar el registro de todas las ventas.
- **Consultar lo que tienen las demás sedes** (el catálogo de la red).
- **Ver estadísticas:** el producto que más dinero deja y los pedidos que menos rindieron.

---

## 2. Ideas básicas antes de empezar

### Las sedes se ayudan entre sí
Si usted pide 25 cafés y su sede tiene 20, el sistema toma los 20 de su sede y **pide los 5 restantes a otra sede** que tenga suficientes (primero a la que más tiene). Usted no tiene que llamar a nadie: todo pasa automáticamente en unos segundos.

### Todo o nada
Un pedido se acepta **solo si se pueden apartar todos los productos y se puede llegar al destino**. Si falla una sola parte (falta un producto, una sede no responde, no hay camino al destino), **se cancela el pedido completo** y todo lo apartado vuelve al inventario. Nunca queda un pedido a medias.

### Primero se aparta, después se confirma
Al pulsar **Enviar pedido**, cada sede que participa **aparta** (reserva) sus unidades por unos segundos, mientras se comprueba que todo está bien:
- **Si todo sale bien,** el pedido se acepta y las unidades **salen del inventario** de cada sede que aportó. Ya no se pueden vender ni usar en otro pedido.
- **Si algo falla,** las unidades apartadas **vuelven a quedar disponibles**, como si nada hubiera pasado.

La **venta** se registra más tarde, **cuando el pedido se entrega**.

- **Existencias:** todas las unidades que hay en la bodega.
- **Reservadas:** las apartadas para un pedido que se está procesando en ese momento. Normalmente es 0; solo sube unos segundos mientras se procesa un pedido.
- **Disponibles:** las que se pueden usar ahora (existencias menos reservadas).

### El vehículo y la red de rutas
Cada sede tiene **un vehículo** que sale a las **11:00** y a las **15:00**. Recorre una red de lugares unidos por carreteras, y cada tramo tarda cierto número de minutos. En cada parada, el sistema elige **el destino pendiente más cercano** desde donde está el vehículo. Después de entregar, vuelve a calcular.

No todos los lugares están conectados entre sí. Por ejemplo, en la red actual, Liberia y Cañas forman una zona aparte, así que el vehículo de Liberia solo puede llegar a Cañas. Un destino al que el vehículo no puede llegar aparece marcado **"(sin ruta desde esta sede)"**, y el pedido se cancela.

### Cada sede ve lo suyo
Los pedidos, las ventas y las estadísticas que ve una sede son **solo de esa sede**. La única información compartida es el **catálogo de la red**: cuántas unidades tiene cada sede de cada producto.

### No hay que guardar nada
Todo se guarda **automáticamente** después de cada operación. Si se cierra la página o se apaga la computadora, los datos siguen ahí al volver a abrir.

---

## 3. Cómo abrir el sistema

1. La persona encargada de la parte técnica enciende las sedes (normalmente con un solo comando; vea `COMO_EJECUTAR.md`).
2. Abra el navegador (Chrome, Edge o Firefox) y escriba la dirección de su sede, por ejemplo **http://127.0.0.1:5003** para San José.
3. Revise el encabezado:
   - debe decir el nombre de **su** sede;
   - la etiqueta de mensajes debe tener el **punto verde** ("Conectada con las otras sedes").

**Atajo:** puede abrir una pestaña directamente agregando su nombre al final de la dirección. Por ejemplo, http://127.0.0.1:5003/#entregas abre directamente la pestaña de entregas. Los nombres son `#pedido`, `#entregas`, `#pedidos`, `#ventas`, `#inventario`, `#catalogo` y `#estadisticas`.

---

## 4. La pantalla: encabezado y pestañas

```
┌───────────────────────────────────────────────────────────────┐
│ [tienda] ConviTEC                ● Conectada con las otras sedes│
│          San José                ◷ Sale a las 11:00            │
│          Sede SJO, San José                                    │
├──────┬──────┬──────────────────────────────┬──────────────────┤
│ LIB  │ ALA  │          San José            │       LIM        │  ← toldo
└───────────────────────────────────────────────────────────────┘
 Hacer pedido | Entregas | Pedidos | Ventas | Inventario | Catálogo de la red | Estadísticas
```

### El encabezado (el rótulo)
- **Nombre y ubicación** de la sede en la que está trabajando.
- **Etiqueta de mensajes:**
  - **Punto verde, "Conectada con las otras sedes":** todo normal; se pueden pedir productos a las demás sedes.
  - **Punto rojo, "Sin conexión: trabaja sola":** la sede no puede hablar con las otras. Puede vender y manejar su propio inventario, pero los pedidos que necesiten productos de otra sede se van a cancelar. Si deja el mouse encima de la etiqueta, aparece la explicación completa. Avise a la persona encargada.
- **"Sale a las…":** la próxima salida del vehículo. Después de las 15:00 dice "11:00 (mañana)".

### El toldo
Es la franja de cuatro colores bajo el encabezado, con un color por sede. La sede en la que está se ve **más ancha** y con su nombre completo. **Si hace clic en otro color, se abre la página de esa sede.**

### Las pestañas
Cambian la información que se ve debajo. La pestaña abierta queda marcada con el color de la sede.

### Avisos
Después de cada acción aparece un aviso arriba de la página, que se va solo a los pocos segundos:
- **Verde:** la acción salió bien (por ejemplo, "Venta registrada: 3 x AGU01 = ₡2 400.").
- **Rojo:** algo no se pudo hacer, y el aviso dice por qué.

### Actualización automática
Cada 15 segundos la página actualiza sola el encabezado y las pestañas **Pedidos, Ventas, Inventario y Catálogo de la red**. Así se ven los cambios que hacen las otras sedes (por ejemplo, cuando otra sede le pide productos a la suya). La pestaña **Entregas** se actualiza cada vez que la abre o pulsa uno de sus botones.

---

## 5. Pestaña por pestaña

### 5.1 Hacer pedido

Para pedir productos que se entregarán a un cliente en algún lugar de la red.

| Parte | Qué es |
|---|---|
| **Producto** | Todos los productos de ConviTEC, con su precio y cuántas unidades hay **en toda la red** (todas las sedes juntas) |
| **Cantidad** y **Agregar** | Suma el producto a la lista. Si agrega el mismo producto dos veces, se suman las cantidades |
| **Tabla del pedido** | Cada producto con su cantidad, precio y subtotal. El botón **Quitar** lo saca de la lista. Abajo aparece el **Total** |
| **¿Dónde se entrega?** | El lugar de entrega, con los minutos que tarda el vehículo desde la sede. Los lugares a los que no se puede llegar dicen "(sin ruta desde esta sede)". La primera vez, el sistema propone el destino más cercano |
| **Enviar pedido** | Envía el pedido. Mientras se procesa, el botón dice "Enviando: reservando en las sedes..." (puede tardar unos segundos si participan otras sedes) |
| **Comprobante** | A la derecha: si se aceptó o por qué no, número de pedido, estado, lugar de entrega, sedes que aportan productos, detalle y total |

### 5.2 Entregas

Para manejar el vehículo y ver por dónde va a pasar.

**Panel del vehículo (arriba):**

| Dato | Qué significa |
|---|---|
| Está en | Lugar donde está el vehículo ahora |
| Próxima salida | 11:00 o 15:00 |
| Recorrido | "Sin salir", o el número del recorrido en curso y su hora de salida |
| Tiempo acumulado | Minutos que lleva el recorrido actual |

**Botones:**

| Botón | Qué hace | Cuándo se puede usar |
|---|---|---|
| **Iniciar salida** | Empieza un recorrido con todos los pedidos pendientes | Si hay pedidos pendientes y no hay otro recorrido en curso |
| **Entregar en la siguiente parada** | El vehículo va al destino más cercano y entrega **todos** los pedidos de ese lugar. Se registran las ventas | Con un recorrido en curso |
| **Terminar recorrido** | Cierra el recorrido. Los pedidos que no se entregaron quedan pendientes para la próxima salida | Con un recorrido en curso |
| **Simular recorrido (1 min = 1 s)** | Hace todo el recorrido solo. Si no hay recorrido, lo inicia. El camión avanza en el mapa a 1 segundo por cada minuto de ruta, con un reloj de la hora simulada y una barra de avance. En cada destino entrega igual que el botón manual | Si hay un destino al que se pueda llegar |
| **Detener simulación** | Pausa la simulación. El tramo que iba a medias no se entrega y el recorrido sigue abierto | Mientras se simula |

Los botones que no se pueden usar en ese momento se ven **más claros** y no responden.

**Debajo del panel:**
- **Red de distribución:** el mapa de lugares y carreteras con los minutos de cada tramo.
  - Círculo oscuro = sede.
  - Círculo amarillo = destino con pedidos por entregar.
  - Anillo punteado = dónde está el vehículo.
  - Línea gruesa del color de la sede = camino a la siguiente parada.
- **Siguiente parada:** a dónde irá el vehículo, cuántos minutos tarda, por qué lugares pasa y qué pedidos entrega ahí.
- **Por entregar:** todos los pedidos pendientes.
- **Plan completo:** el orden en que se visitarían todos los destinos, con los minutos de cada tramo y el acumulado. Si hay un pedido a un destino sin camino, aparece en rojo.
- **Recorridos hechos:** historial de salidas, con paradas, pedidos entregados y tiempo total.

![Pestaña Entregas de San José](../docs/capturas/entregas_y_rutas.png)

### 5.3 Pedidos

Historial de **todos** los pedidos de la sede, del más reciente al más antiguo.

- **Filtros:** Todos, Pendientes, Entregados, Cancelados.
- **Columnas:** número de pedido, fecha, estado, destino, productos, sedes que aportaron, monto y **traslado** (minutos que tardó en llegar, solo en los entregados).
- Los **cancelados** muestran debajo del estado **la razón** de la cancelación.

![Historial de pedidos de Liberia](../docs/capturas/historial_pedidos.png)

### 5.4 Ventas

- Arriba a la derecha: **Ingresos de la sede**, la suma de todas las ventas.
- La tabla muestra cada venta: fecha, **origen** ("Pedido LIB-0001" o "Mostrador"), producto, cantidad, precio unitario y monto.
- Una venta aparece cuando **se entrega un pedido** o cuando se **vende en el mostrador**.

### 5.5 Inventario

Arriba hay tres formularios:

| Formulario | Para qué |
|---|---|
| **Recibir mercadería** | Llegó mercadería de un producto que la sede ya tiene. Elija el producto, la cantidad y pulse **Agregar unidades** |
| **Venta en mostrador** | Un cliente compra en la tienda. Elija el producto y la cantidad, y pulse **Registrar venta**. Baja el inventario y queda registrada la venta |
| **Producto nuevo** | La sede empieza a vender algo que no tenía. Llene código, nombre, descripción, categoría, precio y cantidad inicial, y pulse **Registrar producto** |

Abajo está la **tabla del inventario** de la sede, ordenada por código: código, producto y descripción, categoría, precio, existencias, reservadas y **disponibles** (en negrita).

**Buscar por código:** escriba el código (por ejemplo, `CAF01`) y pulse **Enter**. Aparece un aviso con las unidades disponibles y el precio, y la fila se resalta en la tabla.

### 5.6 Catálogo de la red

Todos los productos de ConviTEC y **cuántas unidades disponibles tiene cada sede** (columnas LIB, ALA, SJO, LIM), más el total. Un guion (-) significa que esa sede no vende ese producto.

Los números de las otras sedes son **el último dato que esa sede envió**. Se actualizan solos cada vez que alguna sede cambia su inventario.

![Catálogo de la red](../docs/capturas/catalogo_global.png)

### 5.7 Estadísticas

- **Producto estrella:** el producto que **más dinero** ha dejado en la sede (unidades vendidas × precio). Muestra los ingresos y las unidades vendidas.
- **Pedidos con peor rendimiento:** los 5 pedidos entregados que menos rindieron.
  - **Rendimiento = monto del pedido ÷ minutos de traslado.**
  - Un pedido de ₡7 000 que tardó 90 minutos rinde ₡77,78 por minuto. Cuanto más bajo, peor: mucho viaje para poca venta.
  - "Sin traslado" significa que se entregó en la misma sede (0 minutos).

---

## 6. Tareas del día a día, paso a paso

### Hacer un pedido para un cliente
1. Abra **Hacer pedido**.
2. Elija el producto, escriba la cantidad y pulse **Agregar**. Repita con cada producto.
3. Revise la tabla y el **Total**. Si se equivocó, use **Quitar**.
4. En **¿Dónde se entrega?**, elija el lugar. Evite los que dicen "(sin ruta desde esta sede)".
5. Pulse **Enviar pedido** y espere unos segundos.
6. Lea el **Comprobante**:
   - en verde, "aceptado": el pedido queda **Pendiente** y se entregará en la próxima salida;
   - en rojo: lea la razón (vea la [sección 7](#7-qué-significa-cada-estado-y-cada-mensaje)), corrija y vuelva a intentar.

### Hacer la salida de las 11:00 o las 15:00
1. Abra **Entregas**.
2. Revise **Por entregar** y el **Plan completo** para saber el orden.
3. Pulse **Iniciar salida**.
4. Cada vez que el vehículo llega a un destino, pulse **Entregar en la siguiente parada**.
5. Cuando ya no quedan destinos, el recorrido **se termina solo** y aparece su tiempo total. Si hay que volver antes, pulse **Terminar recorrido**; lo que falte queda para la próxima salida.

En vez de los pasos 3 a 5, puede pulsar **Simular recorrido** y ver cómo el camión hace todo solo.

### Recibir mercadería
1. **Inventario** → **Recibir mercadería**.
2. Elija el producto, escriba cuántas unidades llegaron y pulse **Agregar unidades**.
3. Las demás sedes verán el cambio en su catálogo en pocos segundos.

### Vender en el mostrador
1. **Inventario** → **Venta en mostrador**.
2. Elija el producto y la cantidad, y pulse **Registrar venta**.
3. Si no hay suficientes unidades **disponibles**, la venta no se hace y aparece un aviso.

### Registrar un producto nuevo
1. **Inventario** → **Producto nuevo**.
2. Llene los campos. **Código, nombre y precio** son obligatorios. El precio debe ser mayor que cero, y la cantidad inicial puede ser 0.
3. Pulse **Registrar producto**. Si el código ya existe en la sede, el sistema le pedirá usar **Agregar unidades**.

### Saber si otra sede tiene un producto
Abra **Catálogo de la red** y busque la fila del producto. Cada columna es una sede.

### Revisar cómo va la sede
- **Ventas:** cuánto se ha vendido en total y en qué.
- **Estadísticas:** el producto estrella y los pedidos que menos rindieron (útil para decidir a qué destinos conviene vender).
- **Pedidos** con el filtro **Cancelados:** para ver qué está fallando.

---

## 7. Qué significa cada estado y cada mensaje

### Estados de un pedido

| Estado | Color | Qué significa |
|---|---|---|
| **Pendiente** | Ámbar | Aceptado; los productos ya salieron del inventario y el pedido espera la próxima salida del vehículo |
| **Entregado** | Verde | Se entregó; ya cuenta como venta y tiene tiempo de traslado |
| **Cancelado** | Rojo | No se pudo completar; ninguna unidad salió del inventario. Debajo se explica la razón |

Un pedido aceptado **no se puede cancelar a mano**; se entrega en una próxima salida.

### Razones por las que se cancela un pedido

| Mensaje (resumido) | Qué pasó | Qué hacer |
|---|---|---|
| "No hay unidades suficientes de CAF02: se pidieron 50 y entre todas las sedes hay 36" | Ni sumando todas las sedes alcanza | Pida menos unidades o espere a que llegue mercadería |
| "No existe una ruta desde … hasta …" | El vehículo de su sede no puede llegar a ese lugar | Elija otro destino. Los que no tienen ruta dicen "(sin ruta desde esta sede)" |
| "No se pudo reservar en todas las sedes. Sin respuesta de: SJO (tiempo agotado)" | Otra sede no contestó a tiempo (se espera unos 8 segundos) | Revise que esa sede esté abierta y vuelva a intentar |
| "No se pudo contactar a la sede … / no está disponible (falló hace poco)" | Esa sede está apagada o sin red | Avise a la persona encargada; vuelva a intentar en un momento |
| "El destino … no existe en la red de distribución" | El lugar no está en el mapa | Elija un lugar de la lista |
| "La cantidad debe ser mayor que cero" | Cantidad vacía, en cero o negativa | Corrija la cantidad |

### Otros avisos comunes

| Aviso | Significado |
|---|---|
| "Ya hay un recorrido en curso. Termínelo antes de iniciar otro." | Pulsó **Iniciar salida** con un recorrido abierto |
| "No hay pedidos pendientes para entregar." | No hay nada que repartir |
| "No hay un recorrido en curso. Inicie una salida primero." | Pulsó **Entregar** sin haber iniciado la salida |
| "No hay suficientes unidades disponibles." | Venta en mostrador con más unidades de las disponibles |
| "El producto … ya existe en esta sede." | Al registrar un producto nuevo con un código que ya existe |
| "El producto … no existe en esta sede." | Búsqueda por código de algo que su sede no tiene |

---

## 8. Preguntas frecuentes

**¿Por qué el comprobante dice que aportan otras sedes si yo hice el pedido?**
Porque a su sede no le alcanzaban las unidades, y el sistema completó el pedido con productos de otras sedes. Esos productos se trasladan a su sede antes de que salga el vehículo, sin costo ni tiempo extra.

**¿Por qué bajó el inventario de mi sede si yo no vendí nada?**
Puede ser que otra sede haya usado productos suyos para completar uno de sus pedidos: al aceptarse ese pedido, las unidades salen de su inventario. Ese pedido y su venta aparecen en la sede que lo hizo, no en la suya.

**¿Por qué el pedido aparece "Pendiente" y no "Entregado"?**
Porque todavía no ha salido el vehículo. Los pedidos se entregan en las salidas de las 11:00 y las 15:00, desde la pestaña **Entregas**.

**¿En qué orden se entregan los pedidos?**
En cada parada, el vehículo va al destino pendiente **más cercano** desde donde está. Si hay varios pedidos para el mismo lugar, se entregan todos juntos en esa visita.

**¿El "traslado" de un pedido es el tiempo desde la sede?**
Es el tiempo **acumulado del recorrido** hasta que el vehículo llegó a ese destino, contando las paradas anteriores.

**¿Puedo ver los pedidos o ventas de otra sede?**
No desde su página: cada sede ve solo lo suyo. Puede abrir la página de la otra sede con el toldo de colores, si tiene permiso para usarla.

**La etiqueta de mensajes está en rojo. ¿Puedo seguir trabajando?**
Sí. Puede vender en mostrador, recibir mercadería y hacer pedidos que solo usen productos de su sede. Los pedidos que necesiten otras sedes se cancelarán hasta que se restablezca la conexión.

**¿Los números del catálogo de otras sedes son exactos?**
Son el último dato que esa sede envió, y se actualizan solos con cada cambio. Si una sede estuvo apagada, su información puede tardar en aparecer hasta que vuelva a abrir.

**¿Qué pasa si cierro el navegador a mitad de un pedido?**
El pedido se procesa en el servidor de la sede, no en el navegador. Revise **Pedidos** para ver si quedó Pendiente o Cancelado.

**¿Qué pasa si se va la luz?**
Los datos se guardan después de cada operación. Al volver a encender la sede, todo sigue como estaba.

**¿Por qué la página se ve con otra letra?**
La letra de la página viene de internet. Sin conexión a internet, se usa una letra del sistema; todo funciona igual.

---

## 9. Lo que el sistema no hace

- No maneja **usuarios ni contraseñas**: quien abre la página de una sede puede usarla.
- No emite **facturas electrónicas** ni procesa **pagos**.
- No permite **cancelar a mano** un pedido ya aceptado, ni **editar** un producto existente (precio o nombre).
- No cobra **tiempo ni costo** por mover productos entre sedes: eso pasa antes de que salga el vehículo.
- El vehículo **no se mueve solo con la hora real**: alguien tiene que pulsar **Iniciar salida** y **Entregar**, o usar **Simular recorrido**.

---

## 10. Glosario

| Palabra | Significado |
|---|---|
| **Sede** | Cada una de las 4 tiendas: Liberia, Alajuela, San José y Limón |
| **Catálogo de la red** | Lista de todos los productos con lo que tiene cada sede |
| **Existencias** | Unidades que hay físicamente en la bodega |
| **Reservadas** | Unidades apartadas por unos segundos mientras se procesa un pedido |
| **Disponibles** | Existencias menos reservadas: lo que se puede usar ahora |
| **Pedido** | Solicitud de productos para entregar a un cliente en un lugar |
| **Destino / punto de entrega** | El lugar donde se entrega un pedido |
| **Salida** | Cuando el vehículo sale a repartir (11:00 o 15:00) |
| **Recorrido** | Todo el viaje de una salida, con sus paradas |
| **Parada** | Cada lugar donde el vehículo entrega pedidos |
| **Traslado** | Minutos acumulados del recorrido hasta llegar al destino del pedido |
| **Rendimiento** | Dinero del pedido dividido entre los minutos de traslado |
| **Producto estrella** | El producto que más ingresos ha dejado en la sede |
| **Comprobante** | El resumen que aparece al enviar un pedido |
| **Toldo** | La franja de 4 colores bajo el encabezado; cada color abre una sede |
| **Mostrador** | Venta directa en la tienda, sin pedido ni entrega |
