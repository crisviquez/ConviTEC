using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Persistencia;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    // Red de distribución: el grafo para dibujarlo, los destinos posibles y el camino más corto (Dijkstra).
    [ApiController]
    [Route("api/rutas")]
    public class RutasController : ControladorBase
    {
        public RutasController(ContextoSede contexto) : base(contexto)
        {
        }

        [HttpGet("grafo")]
        public IActionResult ObtenerGrafo()
        {
            Grafo grafo = Contexto.Grafo;
            GrafoRespuesta dto = new GrafoRespuesta();
            dto.UbicacionSede = Contexto.Recorridos.UbicacionSede;
            dto.Vertices = Convertidor.Textos(grafo.ObtenerVertices());

            ListaDinamica<AristaGrafo> aristas = grafo.ObtenerAristas();
            dto.Aristas = new AristaRespuesta[aristas.Cantidad];
            for (int i = 0; i < aristas.Cantidad; i++)
            {
                AristaRespuesta arista = new AristaRespuesta();
                arista.Origen = aristas.Obtener(i).Origen;
                arista.Destino = aristas.Obtener(i).Destino;
                arista.Minutos = aristas.Obtener(i).Minutos;
                dto.Aristas[i] = arista;
            }

            dto.Sedes = new VerticeSedeRespuesta[Contexto.SedesRed.Cantidad];
            for (int i = 0; i < Contexto.SedesRed.Cantidad; i++)
            {
                SedeConfigurada sede = Contexto.SedesRed.Obtener(i);
                VerticeSedeRespuesta verticeSede = new VerticeSedeRespuesta();
                verticeSede.Codigo = sede.Sede.Codigo;
                verticeSede.Vertice = sede.Vertice;
                dto.Sedes[i] = verticeSede;
            }
            return Ok(dto);
        }

        // Todos los lugares del grafo, indicando si son alcanzables desde esta sede y en cuántos minutos.
        [HttpGet("destinos")]
        public IActionResult Destinos()
        {
            Grafo grafo = Contexto.Grafo;
            ResultadoDijkstra rutas = grafo.Dijkstra(Contexto.Recorridos.UbicacionSede);
            ListaDinamica<string> vertices = grafo.ObtenerVertices();
            DestinoRespuesta[] resultado = new DestinoRespuesta[vertices.Cantidad];
            for (int i = 0; i < vertices.Cantidad; i++)
            {
                string nombre = vertices.Obtener(i);
                DestinoRespuesta destino = new DestinoRespuesta();
                destino.Nombre = nombre;
                destino.Alcanzable = rutas.EsAlcanzable(nombre);
                destino.Minutos = rutas.ObtenerDistancia(nombre);
                destino.EsSede = EsVerticeDeSede(nombre);
                resultado[i] = destino;
            }
            return Ok(resultado);
        }

        // Camino más corto desde esta sede (o desde "origen") hasta "destino".
        [HttpGet("camino")]
        public IActionResult Camino([FromQuery] string destino, [FromQuery] string origen)
        {
            Grafo grafo = Contexto.Grafo;
            if (origen == null || origen.Trim().Length == 0)
            {
                origen = Contexto.Recorridos.UbicacionSede;
            }
            if (grafo.ContieneVertice(origen) == false)
            {
                return Error("El origen no existe en la red: " + origen);
            }
            if (destino == null || grafo.ContieneVertice(destino) == false)
            {
                return Error("El destino no existe en la red: " + destino);
            }

            ResultadoDijkstra rutas = grafo.Dijkstra(origen);
            CaminoRespuesta dto = new CaminoRespuesta();
            dto.Origen = grafo.ObtenerNombreOficial(origen);
            dto.Destino = grafo.ObtenerNombreOficial(destino);
            dto.Alcanzable = rutas.EsAlcanzable(destino);
            dto.Minutos = rutas.ObtenerDistancia(destino);
            dto.Camino = Convertidor.Textos(rutas.ObtenerCamino(destino));
            return Ok(dto);
        }

        private bool EsVerticeDeSede(string vertice)
        {
            int indice = Contexto.Grafo.BuscarIndice(vertice);
            for (int i = 0; i < Contexto.SedesRed.Cantidad; i++)
            {
                if (Contexto.Grafo.BuscarIndice(Contexto.SedesRed.Obtener(i).Vertice) == indice)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
