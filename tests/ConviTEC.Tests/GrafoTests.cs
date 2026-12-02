using System;
using System.IO;
using ConviTEC.Estructuras;
using ConviTEC.Grado;
using Xunit;

namespace ConviTEC.Tests
{
    public class GrafoTests
    {
        [Fact]
        public void CargarDesdeTexto_TablaDelEnunciado_Tiene13VerticesY15Aristas()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();

            Assert.Equal(13, grafo.CantidadVertices);
            Assert.Equal(15, grafo.ObtenerAristas().Cantidad);
            Assert.Equal(65, grafo.ObtenerPeso("Liberia (Sede)", "Cañas"));
            Assert.Equal(65, grafo.ObtenerPeso("Cañas", "Liberia (Sede)"));
        }

        [Fact]
        public void CargarDesdeJson_ArchivoDelRepositorio_SeCarga()
        {
            string ruta = UtilPruebas.BuscarArchivoRepositorio(Path.Combine("datos_ejemplo", "rutas.json"));
            Grafo grafo = Grafo.CargarDesdeJson(ruta);

            Assert.Equal(15, grafo.ObtenerAristas().Cantidad);
        }

        [Fact]
        public void Dijkstra_LiberiaACanas_Es65()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            ResultadoDijkstra resultado = grafo.Dijkstra("LIB");

            Assert.Equal(65, resultado.ObtenerDistancia("Cañas"));
        }

        [Fact]
        public void Dijkstra_SanJoseALimon_EligeElCaminoPorCartago()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            ResultadoDijkstra resultado = grafo.Dijkstra("San José (Sede)");

            // Por Cartago: 45 + 15 + 45 + 75 = 180. Por Guápiles: 70 + 55 + 65 = 190.
            Assert.Equal(180, resultado.ObtenerDistancia("Limón (Sede)"));
            ListaDinamica<string> camino = resultado.ObtenerCamino("Limón (Sede)");
            Assert.Equal(5, camino.Cantidad);
            Assert.Equal("San José (Sede)", camino.Obtener(0));
            Assert.Equal("Cartago", camino.Obtener(1));
            Assert.Equal("Paraíso", camino.Obtener(2));
            Assert.Equal("Turrialba", camino.Obtener(3));
            Assert.Equal("Limón (Sede)", camino.Obtener(4));
        }

        [Fact]
        public void Dijkstra_AlajuelaAPuntarenas_UsaLaRutaDirecta()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            ResultadoDijkstra resultado = grafo.Dijkstra("ALA");

            Assert.Equal(80, resultado.ObtenerDistancia("Puntarenas"));
            Assert.Equal(215, resultado.ObtenerDistancia("LIM"));
        }

        [Fact]
        public void Dijkstra_GuanacasteAislado_NoAlcanzaSanJose()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            ResultadoDijkstra desdeLiberia = grafo.Dijkstra("LIB");
            ResultadoDijkstra desdeSanJose = grafo.Dijkstra("SJO");

            Assert.False(desdeLiberia.EsAlcanzable("San José (Sede)"));
            Assert.Equal(-1, desdeLiberia.ObtenerDistancia("Cartago"));
            Assert.Equal(0, desdeLiberia.ObtenerCamino("Cartago").Cantidad);
            Assert.False(desdeSanJose.EsAlcanzable("Cañas"));
        }

        [Fact]
        public void Dijkstra_OrigenIgualDestino_DistanciaCero()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            ResultadoDijkstra resultado = grafo.Dijkstra("Heredia");

            Assert.Equal(0, resultado.ObtenerDistancia("Heredia"));
            Assert.Equal(1, resultado.ObtenerCamino("Heredia").Cantidad);
        }

        [Fact]
        public void Nombres_SinTildesNiMayusculas_SonElMismoVertice()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();

            Assert.True(grafo.ContieneVertice("canas"));
            Assert.True(grafo.ContieneVertice("SAN JOSE (SEDE)"));
            Assert.Equal("Cañas", grafo.ObtenerNombreOficial("CANAS"));
            Assert.Equal("Limón (Sede)", grafo.ObtenerNombreOficial("lim"));
        }

        [Fact]
        public void DestinoInexistente_NoEsAlcanzableYDijkstraDeOrigenInexistenteFalla()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            ResultadoDijkstra resultado = grafo.Dijkstra("SJO");

            Assert.False(resultado.EsAlcanzable("Marte"));
            Assert.Equal(-1, resultado.ObtenerDistancia("Marte"));
            bool lanzo = false;
            try
            {
                grafo.Dijkstra("Marte");
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void GrafoVacio_NoTieneVerticesNiAristas()
        {
            Grafo grafo = Grafo.CargarDesdeTexto("[]");

            Assert.Equal(0, grafo.CantidadVertices);
            Assert.Equal(0, grafo.ObtenerAristas().Cantidad);
            Assert.False(grafo.ContieneVertice("Cañas"));
        }

        [Fact]
        public void AgregarVertice_Duplicado_NoSeRepite()
        {
            Grafo grafo = new Grafo();
            grafo.AgregarVertice("Cañas");
            grafo.AgregarVertice("CANAS");

            Assert.Equal(1, grafo.CantidadVertices);
        }

        [Fact]
        public void AgregarArista_Repetida_ReemplazaElTiempo()
        {
            Grafo grafo = new Grafo();
            grafo.AgregarArista("A", "B", 10);
            grafo.AgregarArista("B", "A", 7);

            Assert.Equal(7, grafo.ObtenerPeso("A", "B"));
            Assert.Equal(1, grafo.ObtenerAristas().Cantidad);
        }

        [Fact]
        public void AgregarArista_TiempoInvalidoOLazo_LanzaExcepcion()
        {
            Grafo grafo = new Grafo();

            bool lanzo = false;
            try
            {
                grafo.AgregarArista("A", "B", 0);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            bool lanzo2 = false;
            try
            {
                grafo.AgregarArista("A", "B", -5);
            }
            catch (ArgumentException)
            {
                lanzo2 = true;
            }
            Assert.True(lanzo2);
            bool lanzo3 = false;
            try
            {
                grafo.AgregarArista("A", "a", 5);
            }
            catch (ArgumentException)
            {
                lanzo3 = true;
            }
            Assert.True(lanzo3);
        }

        [Fact]
        public void Matriz_CreceConMuchosVertices()
        {
            Grafo grafo = new Grafo();
            for (int i = 0; i < 20; i++)
            {
                grafo.AgregarArista("V" + i, "V" + (i + 1), 1);
            }

            Assert.Equal(21, grafo.CantidadVertices);
            Assert.Equal(20, grafo.Dijkstra("V0").ObtenerDistancia("V20"));
        }

        [Fact]
        public void CargarDesdeTexto_JsonInvalidoOVacio_LanzaInvalidDataException()
        {
            bool lanzo = false;
            try
            {
                Grafo.CargarDesdeTexto("esto no es json");
            }
            catch (InvalidDataException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            bool lanzo2 = false;
            try
            {
                Grafo.CargarDesdeTexto("");
            }
            catch (InvalidDataException)
            {
                lanzo2 = true;
            }
            Assert.True(lanzo2);
            bool lanzo3 = false;
            try
            {
                Grafo.CargarDesdeTexto("[{\"Origen\":\"A\",\"Tiempo\":5}]");
            }
            catch (InvalidDataException)
            {
                lanzo3 = true;
            }
            Assert.True(lanzo3);
            bool lanzo4 = false;
            try
            {
                Grafo.CargarDesdeTexto("[{\"Origen\":\"A\",\"Destino\":\"B\",\"Ruta\":\"R1\",\"Tiempo\":0}]");
            }
            catch (InvalidDataException)
            {
                lanzo4 = true;
            }
            Assert.True(lanzo4);
        }

        [Fact]
        public void CargarDesdeJson_ArchivoInexistente_LanzaFileNotFound()
        {
            bool lanzo = false;
            try
            {
                Grafo.CargarDesdeJson("no_existe_rutas.json");
            }
            catch (FileNotFoundException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void RegistrarAlias_DeVerticeInexistente_LanzaExcepcion()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();

            bool lanzo = false;
            try
            {
                grafo.RegistrarAlias("XXX", "Marte");
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }
    }
}
