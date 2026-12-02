// Dibujo de la red de distribución en SVG.
// Las posiciones se calculan con un algoritmo sencillo de fuerzas (resortes), así funciona
// con cualquier rutas.json aunque cambien las sedes o los lugares.

var ANCHO_GRAFO = 640;
var ALTO_GRAFO = 470;
var posicionesGrafo = null;

function calcularPosiciones(vertices, aristas) {
  var n = vertices.length;
  var x = [];
  var y = [];
  var indice = {};
  var i;
  var j;

  for (i = 0; i < n; i++) {
    indice[vertices[i]] = i;
    x.push(Math.cos((2 * Math.PI * i) / n) * 200);
    y.push(Math.sin((2 * Math.PI * i) / n) * 200);
  }

  var iteraciones = 700;
  for (var paso = 0; paso < iteraciones; paso++) {
    var fx = [];
    var fy = [];
    for (i = 0; i < n; i++) {
      fx.push(0);
      fy.push(0);
    }

    // Repulsión entre todos los pares de lugares.
    for (i = 0; i < n; i++) {
      for (j = i + 1; j < n; j++) {
        var dx = x[i] - x[j];
        var dy = y[i] - y[j];
        var d2 = dx * dx + dy * dy + 0.01;
        var d = Math.sqrt(d2);
        var fuerza = 9000 / d2;
        fx[i] += (fuerza * dx) / d;
        fy[i] += (fuerza * dy) / d;
        fx[j] -= (fuerza * dx) / d;
        fy[j] -= (fuerza * dy) / d;
      }
    }

    // Atracción de las rutas: más minutos = resorte más largo.
    for (var k = 0; k < aristas.length; k++) {
      var a = indice[aristas[k].origen];
      var b = indice[aristas[k].destino];
      var ddx = x[b] - x[a];
      var ddy = y[b] - y[a];
      var dist = Math.sqrt(ddx * ddx + ddy * ddy) + 0.01;
      var ideal = 40 + Math.sqrt(aristas[k].minutos) * 9;
      var resorte = (dist - ideal) * 0.06;
      fx[a] += (resorte * ddx) / dist;
      fy[a] += (resorte * ddy) / dist;
      fx[b] -= (resorte * ddx) / dist;
      fy[b] -= (resorte * ddy) / dist;
    }

    // Gravedad suave hacia el centro para que los componentes aislados no se alejen.
    var temperatura = 12 * (1 - paso / iteraciones) + 0.3;
    for (i = 0; i < n; i++) {
      fx[i] -= x[i] * 0.012;
      fy[i] -= y[i] * 0.012;
      var largo = Math.sqrt(fx[i] * fx[i] + fy[i] * fy[i]);
      if (largo > temperatura) {
        fx[i] = (fx[i] / largo) * temperatura;
        fy[i] = (fy[i] / largo) * temperatura;
      }
      x[i] += fx[i];
      y[i] += fy[i];
    }
  }

  // Escalar al tamaño del dibujo dejando margen para los nombres.
  var minX = Infinity;
  var maxX = -Infinity;
  var minY = Infinity;
  var maxY = -Infinity;
  for (i = 0; i < n; i++) {
    if (x[i] < minX) { minX = x[i]; }
    if (x[i] > maxX) { maxX = x[i]; }
    if (y[i] < minY) { minY = y[i]; }
    if (y[i] > maxY) { maxY = y[i]; }
  }
  var margenX = 80;
  var margenY = 40;
  var anchoDatos = maxX - minX;
  var altoDatos = maxY - minY;
  if (anchoDatos < 1) { anchoDatos = 1; }
  if (altoDatos < 1) { altoDatos = 1; }

  var posiciones = {};
  for (i = 0; i < n; i++) {
    posiciones[vertices[i]] = {
      x: margenX + ((x[i] - minX) / anchoDatos) * (ANCHO_GRAFO - 2 * margenX),
      y: margenY + ((y[i] - minY) / altoDatos) * (ALTO_GRAFO - 2 * margenY)
    };
  }
  return posiciones;
}

function crearElementoSvg(nombre, atributos) {
  var elemento = document.createElementNS("http://www.w3.org/2000/svg", nombre);
  for (var clave in atributos) {
    if (Object.prototype.hasOwnProperty.call(atributos, clave)) {
      elemento.setAttribute(clave, atributos[clave]);
    }
  }
  return elemento;
}

function contiene(lista, valor) {
  if (lista === null || lista === undefined) {
    return false;
  }
  for (var i = 0; i < lista.length; i++) {
    if (lista[i] === valor) {
      return true;
    }
  }
  return false;
}

// La arista (a, b) es parte del camino si a y b aparecen seguidos en él.
function aristaEnCamino(camino, a, b) {
  if (camino === null || camino === undefined) {
    return false;
  }
  for (var i = 0; i + 1 < camino.length; i++) {
    if ((camino[i] === a && camino[i + 1] === b) || (camino[i] === b && camino[i + 1] === a)) {
      return true;
    }
  }
  return false;
}

// datos: { vertices, aristas, sedes, ubicacionSede }
// marcas: { ubicacionActual, destinos: [nombres], camino: [nombres] }
function dibujarGrafo(contenedor, datos, marcas) {
  if (posicionesGrafo === null) {
    posicionesGrafo = calcularPosiciones(datos.vertices, datos.aristas);
  }
  var verticesSede = [];
  for (var s = 0; s < datos.sedes.length; s++) {
    verticesSede.push(datos.sedes[s].vertice);
  }

  var svg = crearElementoSvg("svg", { viewBox: "0 0 " + ANCHO_GRAFO + " " + ALTO_GRAFO, role: "img" });
  var i;

  // Los colores no se escriben aquí: cada elemento lleva una clase y el CSS
  // (sección "Entregas" de estilos.css) le da el color del tema de la sede.

  // Rutas.
  for (i = 0; i < datos.aristas.length; i++) {
    var arista = datos.aristas[i];
    var p1 = posicionesGrafo[arista.origen];
    var p2 = posicionesGrafo[arista.destino];
    var claseArista = "arista";
    if (aristaEnCamino(marcas.camino, arista.origen, arista.destino) === true) {
      claseArista = "arista arista-camino";
    }
    svg.appendChild(crearElementoSvg("line", { x1: p1.x, y1: p1.y, x2: p2.x, y2: p2.y, "class": claseArista }));
    var etiqueta = crearElementoSvg("text", {
      x: (p1.x + p2.x) / 2, y: (p1.y + p2.y) / 2 - 4, "text-anchor": "middle", "class": "minutos"
    });
    etiqueta.textContent = arista.minutos + "'";
    svg.appendChild(etiqueta);
  }

  // Lugares.
  for (i = 0; i < datos.vertices.length; i++) {
    var nombre = datos.vertices[i];
    var p = posicionesGrafo[nombre];
    var claseLugar = "lugar";
    var claseNombre = "nombre-lugar";
    var radio = 7;
    if (contiene(marcas.destinos, nombre) === true) {
      claseLugar = "lugar lugar-destino";
      radio = 9;
    }
    if (contiene(verticesSede, nombre) === true) {
      claseLugar = "lugar lugar-sede";
      claseNombre = "nombre-lugar nombre-sede";
      radio = 9;
    }
    // Distancia del nombre bajo el círculo (más lejos si está el anillo del vehículo).
    var separacion = radio + 14;
    if (nombre === marcas.ubicacionActual) {
      svg.appendChild(crearElementoSvg("circle", { cx: p.x, cy: p.y, r: 16, "class": "anillo-actual" }));
      separacion = 30;
    }
    svg.appendChild(crearElementoSvg("circle", { cx: p.x, cy: p.y, r: radio, "class": claseLugar }));

    var texto = crearElementoSvg("text", {
      x: p.x, y: p.y + separacion, "text-anchor": "middle", "class": claseNombre
    });
    texto.textContent = nombre;
    svg.appendChild(texto);
  }

  contenedor.innerHTML = "";
  contenedor.appendChild(svg);
}

// Posición del vehículo después de avanzar "minuto" minutos por el camino.
// tramos[i] = minutos de la ruta entre camino[i] y camino[i + 1].
function puntoEnCamino(camino, tramos, minuto) {
  if (camino === null || camino === undefined || camino.length === 0) {
    return null;
  }
  var inicio = posicionesGrafo[camino[0]];
  if (camino.length === 1 || tramos.length === 0) {
    return { x: inicio.x, y: inicio.y };
  }
  var restante = minuto;
  for (var i = 0; i < tramos.length; i++) {
    var a = posicionesGrafo[camino[i]];
    var b = posicionesGrafo[camino[i + 1]];
    if (restante <= tramos[i] || i === tramos.length - 1) {
      var fraccion = 1;
      if (tramos[i] > 0) {
        fraccion = restante / tramos[i];
      }
      if (fraccion > 1) {
        fraccion = 1;
      }
      if (fraccion < 0) {
        fraccion = 0;
      }
      return { x: a.x + (b.x - a.x) * fraccion, y: a.y + (b.y - a.y) * fraccion };
    }
    restante = restante - tramos[i];
  }
  return null;
}

// Dibuja (o mueve) el vehículo sobre el grafo ya dibujado en el contenedor.
function colocarVehiculo(contenedor, camino, tramos, minuto) {
  if (posicionesGrafo === null) {
    return;
  }
  var svg = contenedor.querySelector("svg");
  if (svg === null) {
    return;
  }
  var punto = puntoEnCamino(camino, tramos, minuto);
  if (punto === null) {
    return;
  }
  var vehiculo = svg.querySelector("#vehiculoSimulado");
  if (vehiculo === null) {
    vehiculo = crearElementoSvg("g", { id: "vehiculoSimulado" });
    // Círculo del color de la sede con el ícono del camión (definido en index.html) encima.
    vehiculo.appendChild(crearElementoSvg("circle", { r: 15, "class": "vehiculo-fondo" }));
    vehiculo.appendChild(crearElementoSvg("use", { href: "#icono-camion", x: -10, y: -10, width: 20, height: 20, "class": "vehiculo-dibujo" }));
    svg.appendChild(vehiculo);
  }
  vehiculo.setAttribute("transform", "translate(" + punto.x.toFixed(1) + "," + punto.y.toFixed(1) + ")");
}
