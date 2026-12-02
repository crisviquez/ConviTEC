using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using ConviTEC.Estructuras;

namespace ConviTEC.Grado
{
    // Una ruta del grafo (se usa para dibujar la red en la interfaz).
    public class AristaGrafo
    {
        public string Origen { get; set; }
        public string Destino { get; set; }
        public int Minutos { get; set; }

        public AristaGrafo(string origen, string destino, int minutos)
        {
            Origen = origen;
            Destino = destino;
            Minutos = minutos;
        }
    }

    // Grafo no dirigido y ponderado con matriz de adyacencia. El 0 en la matriz significa que no existe arista.
    // Los tiempos deben ser positivos, por lo que 0 es un valor seguro para representar ausencia.
    public class Grafo
    {
        private ListaDinamica<string> vertices;
        private TablaHash<int> indices;
        // Otros nombres para un vértice, por ejemplo "LIB" -> "Liberia (Sede)". Vienen de sedes.json.
        private TablaHash<string> alias;
        private int[,] matriz;

        public Grafo()
        {
            vertices = new ListaDinamica<string>();
            indices = new TablaHash<int>();
            alias = new TablaHash<string>();
            matriz = new int[4, 4];
        }

        public int CantidadVertices
        {
            get { return vertices.Cantidad; }
        }

        public string ObtenerVertice(int indice)
        {
            return vertices.Obtener(indice);
        }

        public ListaDinamica<string> ObtenerVertices()
        {
            ListaDinamica<string> copia = new ListaDinamica<string>();
            for (int i = 0; i < vertices.Cantidad; i++)
            {
                copia.Agregar(vertices.Obtener(i));
            }
            return copia;
        }

        // Cada ruta aparece una sola vez aunque la matriz la guarde en ambos sentidos.
        public ListaDinamica<AristaGrafo> ObtenerAristas()
        {
            ListaDinamica<AristaGrafo> aristas = new ListaDinamica<AristaGrafo>();
            for (int i = 0; i < vertices.Cantidad; i++)
            {
                for (int j = i + 1; j < vertices.Cantidad; j++)
                {
                    if (matriz[i, j] > 0)
                    {
                        aristas.Agregar(new AristaGrafo(vertices.Obtener(i), vertices.Obtener(j), matriz[i, j]));
                    }
                }
            }
            return aristas;
        }

        public bool ContieneVertice(string nombre)
        {
            return BuscarIndice(nombre) >= 0;
        }

        // Devuelve -1 si no existe. Acepta el nombre del vértice o uno de sus alias.
        // No distingue mayúsculas ni tildes: "Canas" y "Cañas" son el mismo vértice.
        public int BuscarIndice(string nombre)
        {
            if (nombre == null || nombre.Trim().Length == 0)
            {
                return -1;
            }
            string clave = Normalizar(nombre);
            if (indices.Contiene(clave) == true)
            {
                return indices.Obtener(clave);
            }
            if (alias.Contiene(clave) == true)
            {
                string vertice = alias.Obtener(clave);
                return indices.Obtener(Normalizar(vertice));
            }
            return -1;
        }

        public int ObtenerIndice(string nombre)
        {
            int indice = BuscarIndice(nombre);
            if (indice < 0)
            {
                throw new ArgumentException("El lugar no existe en la red de distribución: " + nombre, "nombre");
            }
            return indice;
        }

        // Devuelve el nombre tal como aparece en el JSON (por ejemplo "canas" -> "Cañas").
        public string ObtenerNombreOficial(string nombre)
        {
            return vertices.Obtener(ObtenerIndice(nombre));
        }

        public void RegistrarAlias(string nombreAlias, string vertice)
        {
            if (nombreAlias == null || nombreAlias.Trim().Length == 0)
            {
                throw new ArgumentException("El alias no puede estar vacío.", "nombreAlias");
            }
            string oficial = ObtenerNombreOficial(vertice);
            string clave = Normalizar(nombreAlias);
            if (indices.Contiene(clave) == true)
            {
                // El alias ya es el nombre de un vértice; no hace falta registrarlo.
                return;
            }
            alias.Insertar(clave, oficial);
        }

        public void AgregarVertice(string nombre)
        {
            if (nombre == null || nombre.Trim().Length == 0)
            {
                throw new ArgumentException("El nombre del vértice no puede estar vacío.", "nombre");
            }
            string clave = Normalizar(nombre);
            if (indices.Contiene(clave) == true)
            {
                return;
            }

            AsegurarCapacidad(vertices.Cantidad + 1);
            int indice = vertices.Cantidad;
            vertices.Agregar(nombre.Trim());
            indices.Insertar(clave, indice);
        }

        // Si la ruta ya existía, se reemplaza su tiempo.
        public void AgregarArista(string origen, string destino, int minutos)
        {
            if (minutos <= 0)
            {
                throw new ArgumentException("El tiempo de una ruta debe ser mayor que cero.", "minutos");
            }
            AgregarVertice(origen);
            AgregarVertice(destino);
            int i = ObtenerIndice(origen);
            int j = ObtenerIndice(destino);
            if (i == j)
            {
                throw new ArgumentException("Una ruta no puede iniciar y terminar en el mismo lugar: " + origen, "destino");
            }
            matriz[i, j] = minutos;
            matriz[j, i] = minutos;
        }

        // Devuelve 0 si no hay ruta directa o algún lugar no existe.
        public int ObtenerPeso(string origen, string destino)
        {
            int i = BuscarIndice(origen);
            int j = BuscarIndice(destino);
            if (i < 0 || j < 0)
            {
                return 0;
            }
            return matriz[i, j];
        }

        // Dijkstra con arreglos: en cada paso toma el vértice no visitado con menor distancia.
        // Con pocos vértices es suficiente y no necesita cola de prioridad.
        public ResultadoDijkstra Dijkstra(string origen)
        {
            int inicio = ObtenerIndice(origen);
            int n = vertices.Cantidad;
            int[] distancias = new int[n];
            int[] anteriores = new int[n];
            bool[] visitados = new bool[n];

            for (int i = 0; i < n; i++)
            {
                distancias[i] = int.MaxValue;
                anteriores[i] = -1;
                visitados[i] = false;
            }
            distancias[inicio] = 0;

            for (int paso = 0; paso < n; paso++)
            {
                int actual = -1;
                int menor = int.MaxValue;
                for (int i = 0; i < n; i++)
                {
                    if (visitados[i] == false && distancias[i] < menor)
                    {
                        menor = distancias[i];
                        actual = i;
                    }
                }

                // Los vértices que quedan no son alcanzables (otro componente del grafo).
                if (actual < 0)
                {
                    break;
                }
                visitados[actual] = true;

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
            return new ResultadoDijkstra(this, distancias, anteriores, inicio);
        }

        public static Grafo CargarDesdeJson(string ruta)
        {
            if (ruta == null || ruta.Trim().Length == 0)
            {
                throw new ArgumentException("La ruta del JSON es obligatoria.", "ruta");
            }
            if (File.Exists(ruta) == false)
            {
                throw new FileNotFoundException("No se encontró el JSON de rutas.", ruta);
            }
            return CargarDesdeTexto(File.ReadAllText(ruta));
        }

        // Formato: [ { "Origen": "...", "Destino": "...", "Ruta": "R01", "Tiempo": 65 }, ... ]
        public static Grafo CargarDesdeTexto(string json)
        {
            if (json == null || json.Trim().Length == 0)
            {
                throw new InvalidDataException("El JSON de rutas está vacío.");
            }

            RutaDto[] rutas = null;
            try
            {
                rutas = JsonSerializer.Deserialize<RutaDto[]>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("El JSON de rutas no es válido.", ex);
            }
            if (rutas == null)
            {
                throw new InvalidDataException("El JSON de rutas está vacío o no es válido.");
            }

            Grafo grafo = new Grafo();
            for (int i = 0; i < rutas.Length; i++)
            {
                RutaDto rutaDto = rutas[i];
                if (rutaDto == null || rutaDto.Origen == null || rutaDto.Origen.Trim().Length == 0
                    || rutaDto.Destino == null || rutaDto.Destino.Trim().Length == 0)
                {
                    throw new InvalidDataException("La ruta número " + (i + 1) + " debe tener Origen y Destino.");
                }
                try
                {
                    grafo.AgregarArista(rutaDto.Origen, rutaDto.Destino, rutaDto.Tiempo);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidDataException("La ruta " + rutaDto.Ruta + " no es válida: " + ex.Message, ex);
                }
            }
            return grafo;
        }

        // Quita tildes y pasa a mayúsculas para comparar nombres de lugares.
        internal static string Normalizar(string valor)
        {
            if (valor == null)
            {
                return null;
            }
            string descompuesto = valor.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder limpio = new StringBuilder();
            for (int i = 0; i < descompuesto.Length; i++)
            {
                UnicodeCategory categoria = Char.GetUnicodeCategory(descompuesto[i]);
                if (categoria != UnicodeCategory.NonSpacingMark)
                {
                    limpio.Append(descompuesto[i]);
                }
            }
            return limpio.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }

        private void AsegurarCapacidad(int necesaria)
        {
            if (necesaria <= matriz.GetLength(0))
            {
                return;
            }
            int nuevaCapacidad = matriz.GetLength(0) * 2;
            while (nuevaCapacidad < necesaria)
            {
                nuevaCapacidad = nuevaCapacidad * 2;
            }
            int[,] nueva = new int[nuevaCapacidad, nuevaCapacidad];
            for (int i = 0; i < vertices.Cantidad; i++)
            {
                for (int j = 0; j < vertices.Cantidad; j++)
                {
                    nueva[i, j] = matriz[i, j];
                }
            }
            matriz = nueva;
        }
    }

    public class RutaDto
    {
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string Ruta { get; set; }
        public int Tiempo { get; set; }
    }

    public class ResultadoDijkstra
    {
        private Grafo grafo;
        private int[] distancias;
        private int[] anteriores;
        private int inicio;

        internal ResultadoDijkstra(Grafo grafo, int[] distancias, int[] anteriores, int inicio)
        {
            this.grafo = grafo;
            this.distancias = distancias;
            this.anteriores = anteriores;
            this.inicio = inicio;
        }

        public string Origen
        {
            get { return grafo.ObtenerVertice(inicio); }
        }

        public bool EsAlcanzable(string destino)
        {
            int indice = grafo.BuscarIndice(destino);
            if (indice < 0)
            {
                return false;
            }
            return distancias[indice] != int.MaxValue;
        }

        // Devuelve -1 si el destino no existe o no es alcanzable.
        public int ObtenerDistancia(string destino)
        {
            int indice = grafo.BuscarIndice(destino);
            if (indice < 0 || distancias[indice] == int.MaxValue)
            {
                return -1;
            }
            return distancias[indice];
        }

        // Lugares desde el origen hasta el destino (ambos incluidos). Lista vacía si no hay camino.
        // Se recorre "anteriores" hacia atrás con una pila para obtener el orden correcto.
        public ListaDinamica<string> ObtenerCamino(string destino)
        {
            ListaDinamica<string> camino = new ListaDinamica<string>();
            int indice = grafo.BuscarIndice(destino);
            if (indice < 0 || distancias[indice] == int.MaxValue)
            {
                return camino;
            }

            Pila<int> pila = new Pila<int>();
            int actual = indice;
            while (actual >= 0)
            {
                pila.Apilar(actual);
                if (actual == inicio)
                {
                    break;
                }
                actual = anteriores[actual];
            }

            while (pila.EstaVacia() == false)
            {
                camino.Agregar(grafo.ObtenerVertice(pila.Desapilar()));
            }
            return camino;
        }
    }
}
