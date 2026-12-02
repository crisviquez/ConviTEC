// Frontend de una sede de ConviTEC. Habla con la API REST de su propio backend.

var estado = {
  sede: null,
  catalogo: [],
  destinos: [],
  grafo: null,
  lineasPedido: [],
  pedidos: [],
  filtroPedidos: "Todos",
  seccionActiva: "seccionPedido",
  simulacion: { activa: false, detener: false }
};

// ---------- Utilidades ----------

async function pedirJson(url, opciones) {
  var respuesta = await fetch(url, opciones);
  var texto = await respuesta.text();
  var datos = null;
  if (texto.length > 0) {
    datos = JSON.parse(texto);
  }
  if (respuesta.ok === false) {
    var mensaje = "Error " + respuesta.status;
    if (datos !== null && datos.mensaje) {
      mensaje = datos.mensaje;
    }
    throw new Error(mensaje);
  }
  return datos;
}

async function enviarJson(url, cuerpo) {
  return pedirJson(url, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(cuerpo)
  });
}

function esc(valor) {
  if (valor === null || valor === undefined) {
    return "";
  }
  return String(valor)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
}

function colones(monto) {
  return "₡" + Number(monto).toLocaleString("es-CR", { maximumFractionDigits: 2 });
}

function fecha(iso) {
  return new Date(iso).toLocaleString("es-CR", { dateStyle: "short", timeStyle: "short" });
}

function mostrarAviso(texto, esExito) {
  var aviso = document.getElementById("aviso");
  aviso.textContent = texto;
  aviso.classList.remove("oculto");
  if (esExito === true) {
    aviso.classList.add("aviso-exito");
  } else {
    aviso.classList.remove("aviso-exito");
  }
  window.clearTimeout(mostrarAviso.temporizador);
  mostrarAviso.temporizador = window.setTimeout(ocultarAviso, 6000);
}

function ocultarAviso() {
  document.getElementById("aviso").classList.add("oculto");
}

function vacio(texto) {
  return '<div class="vacio">' + esc(texto) + "</div>";
}

function htmlCamino(camino) {
  if (camino === null || camino.length === 0) {
    return "";
  }
  var partes = [];
  for (var i = 0; i < camino.length; i++) {
    partes.push('<span class="paso">' + esc(camino[i]) + "</span>");
  }
  return '<div class="camino">' + partes.join('<span class="flecha">→</span>') + "</div>";
}

function htmlEstado(estadoPedido) {
  return '<span class="estado estado-' + esc(estadoPedido) + '">' + esc(estadoPedido) + "</span>";
}

function htmlDetalles(detalles) {
  var partes = [];
  for (var i = 0; i < detalles.length; i++) {
    partes.push(esc(detalles[i].cantidad) + " × " + esc(detalles[i].nombre) + " (" + esc(detalles[i].codigoProducto) + ")");
  }
  return partes.join("<br>");
}

// Llena un <select> conservando la opción elegida si sigue existiendo.
function llenarSelect(select, opciones) {
  var anterior = select.value;
  var html = "";
  for (var i = 0; i < opciones.length; i++) {
    var deshabilitada = "";
    if (opciones[i].deshabilitada === true) {
      deshabilitada = " disabled";
    }
    html += '<option value="' + esc(opciones[i].valor) + '"' + deshabilitada + ">" + esc(opciones[i].texto) + "</option>";
  }
  select.innerHTML = html;
  if (anterior !== "") {
    for (var j = 0; j < opciones.length; j++) {
      if (opciones[j].valor === anterior) {
        select.value = anterior;
      }
    }
  }
}

// ---------- Encabezado y pestañas ----------

async function cargarSede() {
  try {
    estado.sede = await pedirJson("/api/sede");
    // El tema de colores de la sede: la clase sede-LIB, sede-ALA... cambia las variables CSS.
    document.body.className = "sede-" + estado.sede.codigo;
    document.title = "ConviTEC " + estado.sede.nombre;
    document.getElementById("tituloSede").textContent = estado.sede.nombre;
    document.getElementById("ubicacionSede").textContent = "Sede " + estado.sede.codigo + ", " + estado.sede.ubicacion;
    var insignia = document.getElementById("estadoMensajeria");
    var texto = document.getElementById("textoMensajeria");
    // El texto completo (por ejemplo, el error de RabbitMQ) se ve al pasar el mouse.
    insignia.title = estado.sede.mensajeria;
    if (estado.sede.mensajeriaConectada === true) {
      insignia.className = "insignia";
      texto.textContent = "Conectada con las otras sedes";
    } else {
      insignia.className = "insignia insignia-error";
      texto.textContent = "Sin conexión: trabaja sola";
    }
    document.getElementById("proximaSalida").textContent = "Sale a las " + estado.sede.proximaSalida;
    dibujarToldo();
  } catch (error) {
    document.getElementById("tituloSede").textContent = "No se pudo conectar con el servidor";
    mostrarAviso(error.message, false);
  }
}

// El toldo del encabezado: un enlace por sede, con su color (clase toldo-LIB, toldo-ALA...).
// La sede actual lleva la clase "actual" y muestra su nombre completo.
function dibujarToldo() {
  var html = "";
  for (var i = 0; i < estado.sede.sedes.length; i++) {
    var sede = estado.sede.sedes[i];
    var clase = "toldo-" + sede.codigo;
    var texto = sede.codigo;
    if (sede.codigo === estado.sede.codigo) {
      clase += " actual";
      texto = sede.nombre;
    }
    html += '<a class="' + esc(clase) + '" href="' + esc(sede.url) + '" title="Abrir la sede ' + esc(sede.nombre) + '">' + esc(texto) + "</a>";
  }
  document.getElementById("toldo").innerHTML = html;
}

function cambiarPestana(evento) {
  activarPestana(evento.target);
}

function activarPestana(boton) {
  var seccion = boton.getAttribute("data-seccion");
  if (seccion === null) {
    return;
  }
  history.replaceState(null, "", "#" + seccion.replace("seccion", "").toLowerCase());
  var pestanas = document.querySelectorAll(".pestana");
  for (var i = 0; i < pestanas.length; i++) {
    pestanas[i].classList.remove("activa");
  }
  boton.classList.add("activa");
  var secciones = document.querySelectorAll(".seccion");
  for (var j = 0; j < secciones.length; j++) {
    secciones[j].classList.add("oculto");
  }
  document.getElementById(seccion).classList.remove("oculto");
  estado.seccionActiva = seccion;
  cargarSeccion(seccion);
}

function cargarSeccion(seccion) {
  if (seccion === "seccionPedido") {
    cargarFormularioPedido();
  } else if (seccion === "seccionEntregas") {
    cargarEntregas();
  } else if (seccion === "seccionPedidos") {
    cargarPedidos();
  } else if (seccion === "seccionVentas") {
    cargarVentas();
  } else if (seccion === "seccionInventario") {
    cargarInventario();
  } else if (seccion === "seccionCatalogo") {
    cargarCatalogo();
  } else if (seccion === "seccionEstadisticas") {
    cargarEstadisticas();
  }
}

// ---------- Realizar pedido ----------

async function cargarFormularioPedido() {
  try {
    estado.catalogo = await pedirJson("/api/catalogo");
    estado.destinos = await pedirJson("/api/rutas/destinos");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }

  var opcionesProducto = [];
  for (var i = 0; i < estado.catalogo.length; i++) {
    var p = estado.catalogo[i];
    opcionesProducto.push({
      valor: p.codigo,
      texto: p.nombre + " (" + p.codigo + ") - " + colones(p.precio) + " - " + p.total + " disp. en la red"
    });
  }
  llenarSelect(document.getElementById("pedidoProducto"), opcionesProducto);

  var opcionesDestino = [];
  for (var j = 0; j < estado.destinos.length; j++) {
    var d = estado.destinos[j];
    var texto = d.nombre;
    if (d.alcanzable === true) {
      texto += " (" + d.minutos + " min)";
    } else {
      texto += " (sin ruta desde esta sede)";
    }
    opcionesDestino.push({ valor: d.nombre, texto: texto });
  }
  var selectDestino = document.getElementById("pedidoDestino");
  var habiaEleccion = selectDestino.value !== "";
  llenarSelect(selectDestino, opcionesDestino);
  // La primera vez se propone el destino alcanzable más cercano que no sea la propia sede.
  if (habiaEleccion === false) {
    var mejor = null;
    for (var k = 0; k < estado.destinos.length; k++) {
      var candidato = estado.destinos[k];
      if (candidato.alcanzable === true && candidato.minutos > 0 && (mejor === null || candidato.minutos < mejor.minutos)) {
        mejor = candidato;
      }
    }
    if (mejor !== null) {
      selectDestino.value = mejor.nombre;
    }
  }
  actualizarAyudaDestino();
  dibujarLineasPedido();
}

function buscarEnCatalogo(codigo) {
  for (var i = 0; i < estado.catalogo.length; i++) {
    if (estado.catalogo[i].codigo === codigo) {
      return estado.catalogo[i];
    }
  }
  return null;
}

function actualizarAyudaDestino() {
  var valor = document.getElementById("pedidoDestino").value;
  var ayuda = document.getElementById("ayudaDestino");
  ayuda.textContent = "";
  for (var i = 0; i < estado.destinos.length; i++) {
    if (estado.destinos[i].nombre === valor && estado.destinos[i].alcanzable === false) {
      ayuda.textContent = "Este destino no es alcanzable desde la sede: el pedido será rechazado y se liberarán las reservas.";
    }
  }
}

function agregarLineaPedido() {
  var codigo = document.getElementById("pedidoProducto").value;
  var cantidad = parseInt(document.getElementById("pedidoCantidad").value, 10);
  if (codigo === "") {
    mostrarAviso("Elija un producto.", false);
    return;
  }
  if (isNaN(cantidad) || cantidad <= 0) {
    mostrarAviso("La cantidad debe ser mayor que cero.", false);
    return;
  }
  // Si el producto ya está en el pedido se suman las cantidades.
  for (var i = 0; i < estado.lineasPedido.length; i++) {
    if (estado.lineasPedido[i].codigoProducto === codigo) {
      estado.lineasPedido[i].cantidad += cantidad;
      dibujarLineasPedido();
      return;
    }
  }
  estado.lineasPedido.push({ codigoProducto: codigo, cantidad: cantidad });
  dibujarLineasPedido();
}

function quitarLineaPedido(evento) {
  var posicion = evento.target.getAttribute("data-quitar");
  if (posicion === null) {
    return;
  }
  estado.lineasPedido.splice(parseInt(posicion, 10), 1);
  dibujarLineasPedido();
}

function dibujarLineasPedido() {
  var cuerpo = document.getElementById("lineasPedido");
  var html = "";
  var total = 0;
  for (var i = 0; i < estado.lineasPedido.length; i++) {
    var linea = estado.lineasPedido[i];
    var producto = buscarEnCatalogo(linea.codigoProducto);
    var nombre = linea.codigoProducto;
    var precio = 0;
    if (producto !== null) {
      nombre = producto.nombre;
      precio = producto.precio;
    }
    total += precio * linea.cantidad;
    html += "<tr><td>" + esc(nombre) + ' <span class="codigo">' + esc(linea.codigoProducto) + "</span></td>"
      + '<td class="num">' + esc(linea.cantidad) + "</td>"
      + '<td class="num">' + colones(precio) + "</td>"
      + '<td class="num">' + colones(precio * linea.cantidad) + "</td>"
      + '<td class="num"><button class="boton boton-mini" data-quitar="' + i + '">Quitar</button></td></tr>';
  }
  if (estado.lineasPedido.length === 0) {
    html = '<tr><td colspan="5" class="tenue">Todavía no hay productos. Elija uno arriba y pulse Agregar.</td></tr>';
  }
  cuerpo.innerHTML = html;
  document.getElementById("totalPedido").textContent = colones(total);
}

async function realizarPedido() {
  var destino = document.getElementById("pedidoDestino").value;
  if (estado.lineasPedido.length === 0) {
    mostrarAviso("El pedido debe tener al menos un producto.", false);
    return;
  }
  var boton = document.getElementById("botonRealizarPedido");
  boton.disabled = true;
  boton.textContent = "Enviando: reservando en las sedes...";
  var resultado = document.getElementById("resultadoPedido");
  try {
    var respuesta = await enviarJson("/api/pedidos", { destino: destino, productos: estado.lineasPedido });
    var clase = "mensaje mensaje-error";
    if (respuesta.aceptado === true) {
      clase = "mensaje mensaje-exito";
      estado.lineasPedido = [];
    }
    var html = '<div class="' + clase + '">' + esc(respuesta.mensaje) + "</div>";
    if (respuesta.pedido !== null) {
      html += htmlComprobante(respuesta.pedido);
    }
    resultado.innerHTML = html;
    await cargarFormularioPedido();
  } catch (error) {
    resultado.innerHTML = '<div class="mensaje mensaje-error">' + esc(error.message) + "</div>";
  }
  boton.disabled = false;
  boton.textContent = "Enviar pedido";
}

// Arma el comprobante (tiquete) de un pedido: filas de datos, productos y el monto grande.
function htmlComprobante(pedido) {
  var sedes = "Solo esta sede";
  if (pedido.sedesParticipantes.length > 0) {
    sedes = pedido.sedesParticipantes.join(", ");
  }
  var html = '<div class="fila-comprobante"><span>Pedido</span><strong>' + esc(pedido.id) + "</strong></div>";
  html += '<div class="fila-comprobante"><span>Estado</span>' + htmlEstado(pedido.estado) + "</div>";
  html += '<div class="fila-comprobante"><span>Entrega en</span><span>' + esc(pedido.destino) + "</span></div>";
  html += '<div class="fila-comprobante"><span>Sedes que aportan</span><span>' + esc(sedes) + "</span></div>";
  html += '<div class="linea-punteada"></div>';
  html += "<p>" + htmlDetalles(pedido.detalles) + "</p>";
  html += '<div class="linea-punteada"></div>';
  html += '<div class="fila-comprobante"><span>Total</span><span class="monto">' + colones(pedido.montoTotal) + "</span></div>";
  return html;
}

// ---------- Entregas y rutas ----------

async function cargarEntregas() {
  var datos;
  var plan;
  var recorridos;
  try {
    if (estado.grafo === null) {
      estado.grafo = await pedirJson("/api/rutas/grafo");
    }
    datos = await pedirJson("/api/entregas");
    plan = await pedirJson("/api/entregas/plan");
    recorridos = await pedirJson("/api/entregas/recorridos");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }

  document.getElementById("ubicacionVehiculo").textContent = datos.ubicacionActual;
  document.getElementById("salidaVehiculo").textContent = datos.proximaSalida;
  var enCurso = datos.recorridoActual !== null;
  if (enCurso === true) {
    document.getElementById("estadoRecorrido").textContent = datos.recorridoActual.id + " · salida " + datos.recorridoActual.salida;
    document.getElementById("tiempoRecorrido").textContent = datos.recorridoActual.tiempoTotal + " min";
  } else {
    document.getElementById("estadoRecorrido").textContent = "Sin salir";
    document.getElementById("tiempoRecorrido").textContent = "0 min";
  }
  document.getElementById("botonIniciarRecorrido").disabled = enCurso === true || datos.pendientes.length === 0;
  document.getElementById("botonEntregar").disabled = enCurso === false || datos.siguiente === null;
  document.getElementById("botonFinalizar").disabled = enCurso === false;
  document.getElementById("botonSimular").disabled = datos.siguiente === null;
  actualizarBotonesSimulacion();

  // Siguiente punto.
  var siguiente = document.getElementById("siguientePunto");
  var camino = [];
  if (datos.siguiente === null) {
    siguiente.innerHTML = vacio("No hay paradas pendientes a las que se pueda llegar.");
  } else {
    camino = datos.siguiente.camino;
    var ids = [];
    for (var i = 0; i < datos.siguiente.pedidos.length; i++) {
      ids.push(datos.siguiente.pedidos[i].id);
    }
    siguiente.innerHTML = '<div class="siguiente-parada"><p class="destino">' + esc(datos.siguiente.destino) + "</p>"
      + "<p>A " + esc(datos.siguiente.minutos) + " min de " + esc(datos.ubicacionActual) + "</p>" + htmlCamino(camino)
      + '<p class="pequeno">Se entregan aquí: ' + esc(ids.join(", ")) + "</p></div>";
  }

  // Pendientes.
  var destinos = [];
  var htmlPendientes = "";
  if (datos.pendientes.length === 0) {
    htmlPendientes = vacio("No hay pedidos por entregar.");
  } else {
    htmlPendientes = '<table class="tabla"><thead><tr><th>Pedido</th><th>Destino</th><th>Productos</th><th class="num">Monto</th></tr></thead><tbody>';
    for (var j = 0; j < datos.pendientes.length; j++) {
      var pedido = datos.pendientes[j];
      destinos.push(pedido.destino);
      htmlPendientes += "<tr><td>" + esc(pedido.id) + "</td><td>" + esc(pedido.destino) + "</td><td>" + htmlDetalles(pedido.detalles)
        + '</td><td class="num">' + colones(pedido.montoTotal) + "</td></tr>";
    }
    htmlPendientes += "</tbody></table>";
  }
  document.getElementById("listaPendientes").innerHTML = htmlPendientes;

  // Plan completo.
  var htmlPlan = "";
  if (plan.paradas.length === 0) {
    htmlPlan = vacio("No hay paradas que planear.");
  } else {
    htmlPlan = '<table class="tabla"><thead><tr><th>#</th><th>Destino</th><th class="num">Tramo</th><th class="num">Acumulado</th><th>Pedidos</th></tr></thead><tbody>';
    for (var k = 0; k < plan.paradas.length; k++) {
      var parada = plan.paradas[k];
      var idsParada = [];
      for (var m = 0; m < parada.pedidos.length; m++) {
        idsParada.push(parada.pedidos[m].id);
      }
      htmlPlan += "<tr><td>" + (k + 1) + "</td><td>" + esc(parada.destino) + htmlCamino(parada.camino) + '</td><td class="num">'
        + esc(parada.minutos) + ' min</td><td class="num">' + esc(parada.minutosAcumulados) + " min</td><td>" + esc(idsParada.join(", ")) + "</td></tr>";
    }
    htmlPlan += "</tbody><tfoot><tr><td colspan=\"3\">Tiempo total del recorrido</td><td class=\"num\">" + esc(plan.tiempoTotal) + " min</td><td></td></tr></tfoot></table>";
  }
  if (plan.inalcanzables.length > 0) {
    var idsMalos = [];
    for (var q = 0; q < plan.inalcanzables.length; q++) {
      idsMalos.push(plan.inalcanzables[q].id + " → " + plan.inalcanzables[q].destino);
    }
    htmlPlan += '<div class="mensaje mensaje-error">No hay camino para llegar a: ' + esc(idsMalos.join(", ")) + "</div>";
  }
  document.getElementById("planCompleto").innerHTML = htmlPlan;

  // Recorridos.
  var htmlRecorridos = "";
  if (recorridos.length === 0) {
    htmlRecorridos = vacio("El vehículo todavía no ha hecho ningún recorrido.");
  } else {
    htmlRecorridos = '<table class="tabla"><thead><tr><th>Recorrido</th><th>Salida</th><th>Estado</th><th>Paradas</th><th class="num">Pedidos</th><th class="num">Tiempo total</th></tr></thead><tbody>';
    for (var r = recorridos.length - 1; r >= 0; r--) {
      var recorrido = recorridos[r];
      var paradas = [];
      for (var t = 0; t < recorrido.paradas.length; t++) {
        paradas.push(recorrido.paradas[t].destino + " (" + recorrido.paradas[t].minutosAcumulados + "')");
      }
      htmlRecorridos += "<tr><td>" + esc(recorrido.id) + '<br><span class="tenue pequeno">' + esc(fecha(recorrido.fechaInicio)) + "</span></td><td>"
        + esc(recorrido.salida) + "</td><td>" + esc(recorrido.estado) + "</td><td>" + esc(paradas.join(" → ")) + '</td><td class="num">'
        + esc(recorrido.pedidosEntregados) + '</td><td class="num">' + esc(recorrido.tiempoTotal) + " min</td></tr>";
    }
    htmlRecorridos += "</tbody></table>";
  }
  document.getElementById("listaRecorridos").innerHTML = htmlRecorridos;

  dibujarGrafo(document.getElementById("contenedorGrafo"), estado.grafo, {
    ubicacionActual: datos.ubicacionActual,
    destinos: destinos,
    camino: camino
  });
}

async function iniciarRecorrido() {
  try {
    var recorrido = await enviarJson("/api/entregas/iniciar", {});
    mostrarAviso("Recorrido " + recorrido.id + " iniciado (salida " + recorrido.salida + ").", true);
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarEntregas();
}

async function entregarSiguiente() {
  try {
    var respuesta = await enviarJson("/api/entregas/entregar", {});
    mostrarAviso(respuesta.mensaje, true);
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarEntregas();
}

async function finalizarRecorrido() {
  try {
    var recorrido = await enviarJson("/api/entregas/finalizar", {});
    mostrarAviso("Recorrido " + recorrido.id + " finalizado. Tiempo total: " + recorrido.tiempoTotal + " min.", true);
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarEntregas();
}

// ---------- Simulación del recorrido ----------
// El vehículo avanza por el grafo a 1 segundo por cada minuto de ruta. Al llegar a cada destino
// se llama al mismo endpoint que el botón "Entregar en la siguiente parada" (Dijkstra en el backend),
// así que la simulación registra las mismas entregas, ventas y tiempos que el modo manual.

var MILISEGUNDOS_POR_MINUTO = 1000;

function esperar(milisegundos) {
  function ejecutor(resolver) {
    window.setTimeout(resolver, milisegundos);
  }
  return new Promise(ejecutor);
}

function minutosEntre(origen, destino) {
  var aristas = estado.grafo.aristas;
  for (var i = 0; i < aristas.length; i++) {
    var arista = aristas[i];
    if ((arista.origen === origen && arista.destino === destino) || (arista.origen === destino && arista.destino === origen)) {
      return arista.minutos;
    }
  }
  return 0;
}

function dosDigitos(numero) {
  if (numero < 10) {
    return "0" + numero;
  }
  return String(numero);
}

// Hora de salida ("11:00" o "15:00 (mañana)") + minutos recorridos.
function horaSimulada(salida, minutos) {
  var partes = String(salida).substring(0, 5).split(":");
  var total = Number(partes[0]) * 60 + Number(partes[1]) + Math.floor(minutos);
  if (isNaN(total)) {
    return "--:--";
  }
  return dosDigitos(Math.floor(total / 60) % 24) + ":" + dosDigitos(total % 60);
}

function actualizarBotonesSimulacion() {
  var activa = estado.simulacion.activa === true;
  if (activa === true) {
    document.getElementById("botonIniciarRecorrido").disabled = true;
    document.getElementById("botonEntregar").disabled = true;
    document.getElementById("botonFinalizar").disabled = true;
    document.getElementById("botonSimular").classList.add("oculto");
    document.getElementById("botonDetenerSimulacion").classList.remove("oculto");
  } else {
    document.getElementById("botonSimular").classList.remove("oculto");
    document.getElementById("botonDetenerSimulacion").classList.add("oculto");
  }
}

function mostrarSimulacion(titulo, hora, porcentaje, detalle) {
  document.getElementById("panelSimulacion").classList.remove("oculto");
  document.getElementById("simulacionTitulo").textContent = titulo;
  document.getElementById("simulacionHora").textContent = hora;
  document.getElementById("simulacionBarra").style.width = porcentaje + "%";
  document.getElementById("simulacionDetalle").textContent = detalle;
}

// Mueve el vehículo hasta el siguiente destino. Devuelve false si se detuvo la simulación.
async function animarTramo(datos) {
  var siguiente = datos.siguiente;
  var camino = siguiente.camino;
  var tramos = [];
  for (var i = 0; i + 1 < camino.length; i++) {
    tramos.push(minutosEntre(camino[i], camino[i + 1]));
  }
  var minutosTramo = siguiente.minutos;
  var acumulado = datos.recorridoActual.tiempoTotal;
  var salida = datos.recorridoActual.salida;
  var duracion = minutosTramo * MILISEGUNDOS_POR_MINUTO;
  var contenedor = document.getElementById("contenedorGrafo");
  var inicio = performance.now();
  var transcurrido = 0;

  while (transcurrido < duracion) {
    if (estado.simulacion.detener === true) {
      return false;
    }
    var minuto = transcurrido / MILISEGUNDOS_POR_MINUTO;
    colocarVehiculo(contenedor, camino, tramos, minuto);
    document.getElementById("tiempoRecorrido").textContent = (acumulado + Math.floor(minuto)) + " min";
    mostrarSimulacion("En camino a " + siguiente.destino, horaSimulada(salida, acumulado + minuto), (minuto / minutosTramo) * 100,
      "Tramo: " + Math.floor(minuto) + " de " + minutosTramo + " min · Acumulado del recorrido: " + (acumulado + Math.floor(minuto)) + " min · "
      + siguiente.pedidos.length + " pedido(s) por entregar aquí");
    await esperar(50);
    transcurrido = performance.now() - inicio;
  }
  colocarVehiculo(contenedor, camino, tramos, minutosTramo);
  mostrarSimulacion("Entregando en " + siguiente.destino, horaSimulada(salida, acumulado + minutosTramo), 100,
    "Llegó después de " + minutosTramo + " min · Acumulado del recorrido: " + (acumulado + minutosTramo) + " min");
  return true;
}

async function simularRecorrido() {
  if (estado.simulacion.activa === true) {
    return;
  }
  estado.simulacion.activa = true;
  estado.simulacion.detener = false;
  actualizarBotonesSimulacion();

  var ultimo = null;
  var terminado = false;
  try {
    var datos = await pedirJson("/api/entregas");
    if (datos.recorridoActual === null) {
      var nuevo = await enviarJson("/api/entregas/iniciar", {});
      mostrarAviso("Recorrido " + nuevo.id + " iniciado (salida " + nuevo.salida + "). Simulando a 1 min = 1 s.", true);
      await cargarEntregas();
      datos = await pedirJson("/api/entregas");
    }

    while (terminado === false && estado.simulacion.detener === false) {
      if (datos.siguiente === null) {
        // Quedan pedidos sin ruta (o ninguno): se cierra el recorrido.
        ultimo = await enviarJson("/api/entregas/finalizar", {});
        terminado = true;
      } else {
        var llego = await animarTramo(datos);
        if (llego === true) {
          var respuesta = await enviarJson("/api/entregas/entregar", {});
          mostrarAviso(respuesta.mensaje, true);
          ultimo = respuesta.recorrido;
          await esperar(600);
          await cargarEntregas();
          datos = await pedirJson("/api/entregas");
          if (datos.recorridoActual === null) {
            terminado = true;
          }
        }
      }
    }
  } catch (error) {
    mostrarAviso(error.message, false);
  }

  estado.simulacion.activa = false;
  await cargarEntregas();
  if (terminado === true && ultimo !== null) {
    mostrarSimulacion("Recorrido " + ultimo.id + " finalizado", horaSimulada(ultimo.salida, ultimo.tiempoTotal), 100,
      "Tiempo total: " + ultimo.tiempoTotal + " min · " + ultimo.paradas.length + " parada(s) · " + ultimo.pedidosEntregados + " pedido(s) entregados");
    mostrarAviso("Recorrido " + ultimo.id + " finalizado. Tiempo total: " + ultimo.tiempoTotal + " min.", true);
  } else if (estado.simulacion.detener === true) {
    mostrarSimulacion("Simulación detenida", "--:--", 0,
      "El recorrido sigue en curso. Puede seguir con \"Entregar en la siguiente parada\" o volver a simular.");
  }
}

function detenerSimulacion() {
  estado.simulacion.detener = true;
}

// ---------- Pedidos ----------

async function cargarPedidos() {
  try {
    estado.pedidos = await pedirJson("/api/pedidos");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }
  dibujarPedidos();
}

function cambiarFiltroPedidos(evento) {
  var filtro = evento.target.getAttribute("data-filtro");
  if (filtro === null) {
    return;
  }
  estado.filtroPedidos = filtro;
  var botones = document.querySelectorAll(".filtro");
  for (var i = 0; i < botones.length; i++) {
    botones[i].classList.remove("activo");
  }
  evento.target.classList.add("activo");
  dibujarPedidos();
}

function dibujarPedidos() {
  var html = '<table class="tabla"><thead><tr><th>Pedido</th><th>Fecha</th><th>Estado</th><th>Destino</th><th>Productos</th><th>Sedes</th>'
    + '<th class="num">Monto</th><th class="num">Traslado</th></tr></thead><tbody>';
  var cantidad = 0;
  for (var i = estado.pedidos.length - 1; i >= 0; i--) {
    var pedido = estado.pedidos[i];
    if (estado.filtroPedidos !== "Todos" && pedido.estado !== estado.filtroPedidos) {
      continue;
    }
    cantidad++;
    var traslado = "-";
    if (pedido.estado === "Entregado") {
      traslado = pedido.tiempoTraslado + " min";
    }
    var motivo = "";
    if (pedido.motivo !== null && pedido.motivo !== "") {
      motivo = '<p class="detalle-pedido">' + esc(pedido.motivo) + "</p>";
    }
    html += "<tr><td>" + esc(pedido.id) + "</td><td>" + esc(fecha(pedido.fecha)) + "</td><td>" + htmlEstado(pedido.estado) + motivo + "</td><td>"
      + esc(pedido.destino) + "</td><td>" + htmlDetalles(pedido.detalles) + "</td><td>" + esc(pedido.sedesParticipantes.join(", "))
      + '</td><td class="num">' + colones(pedido.montoTotal) + '</td><td class="num">' + esc(traslado) + "</td></tr>";
  }
  html += "</tbody></table>";
  if (cantidad === 0) {
    html = vacio("No hay pedidos con este estado.");
  }
  document.getElementById("tablaPedidos").innerHTML = html;
}

// ---------- Ventas ----------

async function cargarVentas() {
  var datos;
  try {
    datos = await pedirJson("/api/ventas");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }
  document.getElementById("totalIngresos").textContent = colones(datos.totalIngresos);
  if (datos.ventas.length === 0) {
    document.getElementById("tablaVentas").innerHTML = vacio("Todavía no hay ventas en esta sede.");
    return;
  }
  var html = '<table class="tabla"><thead><tr><th>Fecha</th><th>Origen</th><th>Producto</th><th class="num">Cantidad</th>'
    + '<th class="num">Precio unitario</th><th class="num">Monto</th></tr></thead><tbody>';
  for (var i = datos.ventas.length - 1; i >= 0; i--) {
    var venta = datos.ventas[i];
    var origen = "Mostrador";
    if (venta.idPedido !== null && venta.idPedido !== "") {
      origen = "Pedido " + venta.idPedido;
    }
    html += "<tr><td>" + esc(fecha(venta.fecha)) + "</td><td>" + esc(origen) + "</td><td>" + esc(venta.nombre) + ' <span class="codigo">'
      + esc(venta.codigoProducto) + '</span></td><td class="num">' + esc(venta.cantidad) + '</td><td class="num">' + colones(venta.precioUnitario)
      + '</td><td class="num">' + colones(venta.montoTotal) + "</td></tr>";
  }
  html += "</tbody></table>";
  document.getElementById("tablaVentas").innerHTML = html;
}

// ---------- Inventario local ----------

async function cargarInventario() {
  var items;
  try {
    items = await pedirJson("/api/inventario");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }

  var opciones = [];
  var html = '<table class="tabla"><thead><tr><th>Código</th><th>Producto</th><th>Categoría</th><th class="num">Precio</th>'
    + '<th class="num">Existencias</th><th class="num">Reservadas</th><th class="num">Disponibles</th></tr></thead><tbody>';
  var buscado = document.getElementById("buscarCodigo").value.trim().toUpperCase();
  for (var i = 0; i < items.length; i++) {
    var item = items[i];
    opciones.push({ valor: item.codigo, texto: item.nombre + " (" + item.codigo + ") - " + item.disponible + " disp." });
    var clase = "";
    if (buscado !== "" && item.codigo.toUpperCase() === buscado) {
      clase = ' class="resaltado"';
    }
    html += "<tr" + clase + "><td>" + esc(item.codigo) + "</td><td>" + esc(item.nombre) + '<br><span class="tenue pequeno">' + esc(item.descripcion)
      + "</span></td><td>" + esc(item.categoria) + '</td><td class="num">' + colones(item.precio) + '</td><td class="num">' + esc(item.cantidad)
      + '</td><td class="num">' + esc(item.reservada) + '</td><td class="num"><strong>' + esc(item.disponible) + "</strong></td></tr>";
  }
  html += "</tbody></table>";
  if (items.length === 0) {
    html = vacio("La sede todavía no tiene productos. Registre uno con el formulario de arriba.");
  }
  document.getElementById("tablaInventario").innerHTML = html;
  llenarSelect(document.getElementById("unidadesProducto"), opciones);
  llenarSelect(document.getElementById("ventaProducto"), opciones);
}

async function buscarPorCodigo(evento) {
  if (evento.key !== "Enter") {
    return;
  }
  var codigo = document.getElementById("buscarCodigo").value.trim();
  if (codigo === "") {
    await cargarInventario();
    return;
  }
  try {
    var item = await pedirJson("/api/inventario/" + encodeURIComponent(codigo));
    mostrarAviso(item.nombre + ": " + item.disponible + " disponibles de " + item.cantidad + " (" + colones(item.precio) + ").", true);
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarInventario();
}

async function agregarUnidades() {
  var cuerpo = {
    codigoProducto: document.getElementById("unidadesProducto").value,
    cantidad: parseInt(document.getElementById("unidadesCantidad").value, 10)
  };
  try {
    var respuesta = await enviarJson("/api/inventario/unidades", cuerpo);
    mostrarAviso(respuesta.mensaje, true);
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarInventario();
}

async function venderEnMostrador() {
  var cuerpo = {
    codigoProducto: document.getElementById("ventaProducto").value,
    cantidad: parseInt(document.getElementById("ventaCantidad").value, 10)
  };
  try {
    var respuesta = await enviarJson("/api/inventario/ventas", cuerpo);
    mostrarAviso(respuesta.mensaje, true);
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarInventario();
}

async function registrarProducto() {
  var cuerpo = {
    codigo: document.getElementById("nuevoCodigo").value,
    nombre: document.getElementById("nuevoNombre").value,
    descripcion: document.getElementById("nuevoDescripcion").value,
    categoria: document.getElementById("nuevoCategoria").value,
    precio: parseFloat(document.getElementById("nuevoPrecio").value || "0"),
    cantidad: parseInt(document.getElementById("nuevoCantidad").value || "0", 10)
  };
  try {
    var respuesta = await enviarJson("/api/inventario/productos", cuerpo);
    mostrarAviso(respuesta.mensaje, true);
    var campos = ["nuevoCodigo", "nuevoNombre", "nuevoDescripcion", "nuevoCategoria", "nuevoPrecio", "nuevoCantidad"];
    for (var i = 0; i < campos.length; i++) {
      document.getElementById(campos[i]).value = "";
    }
  } catch (error) {
    mostrarAviso(error.message, false);
  }
  await cargarInventario();
}

// ---------- Catálogo global ----------

async function cargarCatalogo() {
  var catalogo;
  try {
    catalogo = await pedirJson("/api/catalogo");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }
  if (catalogo.length === 0) {
    document.getElementById("tablaCatalogo").innerHTML = vacio("Ninguna sede ha registrado productos todavía.");
    return;
  }
  var sedes = [];
  if (estado.sede !== null) {
    sedes = estado.sede.sedes;
  }
  var html = '<table class="tabla"><thead><tr><th>Código</th><th>Producto</th><th>Categoría</th><th class="num">Precio</th>';
  for (var s = 0; s < sedes.length; s++) {
    html += '<th class="num">' + esc(sedes[s].codigo) + "</th>";
  }
  html += '<th class="num">Total</th></tr></thead><tbody>';
  for (var i = 0; i < catalogo.length; i++) {
    var producto = catalogo[i];
    html += "<tr><td>" + esc(producto.codigo) + "</td><td>" + esc(producto.nombre) + '<br><span class="tenue pequeno">' + esc(producto.descripcion)
      + "</span></td><td>" + esc(producto.categoria) + '</td><td class="num">' + colones(producto.precio) + "</td>";
    for (var t = 0; t < sedes.length; t++) {
      var cantidad = "-";
      for (var e = 0; e < producto.existencias.length; e++) {
        if (producto.existencias[e].codigoSede === sedes[t].codigo) {
          cantidad = producto.existencias[e].cantidad;
        }
      }
      html += '<td class="num">' + esc(cantidad) + "</td>";
    }
    html += '<td class="num"><strong>' + esc(producto.total) + "</strong></td></tr>";
  }
  html += "</tbody></table>";
  document.getElementById("tablaCatalogo").innerHTML = html;
}

// ---------- Estadísticas ----------

async function cargarEstadisticas() {
  var estrella;
  var peores;
  try {
    estrella = await pedirJson("/api/estadisticas/estrella");
    peores = await pedirJson("/api/estadisticas/peores?cantidad=5");
  } catch (error) {
    mostrarAviso(error.message, false);
    return;
  }

  if (estrella.hayVentas === false) {
    document.getElementById("productoEstrella").innerHTML = vacio("El producto estrella aparece cuando la sede registre su primera venta.");
  } else {
    // Producto estrella: el que más ingresos generó (unidades vendidas × precio unitario).
    document.getElementById("productoEstrella").innerHTML = '<div class="estrella">'
      + "<span>Producto estrella: el que más dinero ha dejado en la sede</span>"
      + '<p class="nombre">' + esc(estrella.nombre) + " (" + esc(estrella.codigoProducto) + ")</p>"
      + '<div class="cifras"><div><strong>' + colones(estrella.ingreso) + "</strong><span>en ingresos</span></div>"
      + "<div><strong>" + esc(estrella.unidadesVendidas) + "</strong><span>unidades vendidas</span></div></div></div>";
  }

  if (peores.length === 0) {
    document.getElementById("peoresPedidos").innerHTML = vacio("Todavía no hay pedidos entregados para comparar.");
    return;
  }
  var html = '<table class="tabla"><thead><tr><th>#</th><th>Pedido</th><th>Destino</th><th class="num">Monto</th>'
    + '<th class="num">Traslado</th><th class="num">Rendimiento</th></tr></thead><tbody>';
  for (var i = 0; i < peores.length; i++) {
    var p = peores[i];
    var rendimiento = colones(p.rendimiento) + "/min";
    if (p.sinTraslado === true) {
      rendimiento = "Sin traslado";
    }
    html += "<tr><td>" + (i + 1) + "</td><td>" + esc(p.idPedido) + "</td><td>" + esc(p.destino) + '</td><td class="num">' + colones(p.monto)
      + '</td><td class="num">' + esc(p.tiempoTraslado) + ' min</td><td class="num">' + esc(rendimiento) + "</td></tr>";
  }
  html += "</tbody></table>";
  document.getElementById("peoresPedidos").innerHTML = html;
}

// ---------- Inicio ----------

// Refresca el encabezado y las secciones de solo consulta (para ver los cambios que llegan por mensajes).
function refrescarPeriodicamente() {
  cargarSede();
  if (estado.seccionActiva === "seccionCatalogo" || estado.seccionActiva === "seccionInventario"
    || estado.seccionActiva === "seccionPedidos" || estado.seccionActiva === "seccionVentas") {
    cargarSeccion(estado.seccionActiva);
  }
}

async function iniciar() {
  document.getElementById("pestanas").addEventListener("click", cambiarPestana);
  document.getElementById("botonAgregarLinea").addEventListener("click", agregarLineaPedido);
  document.getElementById("lineasPedido").addEventListener("click", quitarLineaPedido);
  document.getElementById("pedidoDestino").addEventListener("change", actualizarAyudaDestino);
  document.getElementById("botonRealizarPedido").addEventListener("click", realizarPedido);
  document.getElementById("botonIniciarRecorrido").addEventListener("click", iniciarRecorrido);
  document.getElementById("botonEntregar").addEventListener("click", entregarSiguiente);
  document.getElementById("botonFinalizar").addEventListener("click", finalizarRecorrido);
  document.getElementById("botonSimular").addEventListener("click", simularRecorrido);
  document.getElementById("botonDetenerSimulacion").addEventListener("click", detenerSimulacion);
  document.getElementById("filtrosPedidos").addEventListener("click", cambiarFiltroPedidos);
  document.getElementById("buscarCodigo").addEventListener("keyup", buscarPorCodigo);
  document.getElementById("botonAgregarUnidades").addEventListener("click", agregarUnidades);
  document.getElementById("botonVender").addEventListener("click", venderEnMostrador);
  document.getElementById("botonNuevoProducto").addEventListener("click", registrarProducto);

  await cargarSede();

  // Permite abrir una pestaña directamente, por ejemplo http://127.0.0.1:5003/#entregas
  var botonInicial = null;
  if (location.hash.length > 1) {
    var pestanas = document.querySelectorAll(".pestana");
    for (var i = 0; i < pestanas.length; i++) {
      var nombre = pestanas[i].getAttribute("data-seccion").replace("seccion", "").toLowerCase();
      if ("#" + nombre === location.hash.toLowerCase()) {
        botonInicial = pestanas[i];
      }
    }
  }
  if (botonInicial !== null) {
    activarPestana(botonInicial);
  } else {
    await cargarFormularioPedido();
  }
  window.setInterval(refrescarPeriodicamente, 15000);
}

iniciar();
