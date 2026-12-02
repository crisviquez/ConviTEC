using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Persistencia
{
    // Fila de sedes.json. Solo para leer el JSON.
    public class SedeConfigDto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public string Vertice { get; set; }
        public string Url { get; set; }
    }

    // Una sede de la red: sus datos, el vértice del grafo donde está y su dirección web.
    public class SedeConfigurada
    {
        public Sede Sede { get; set; }
        public string Vertice { get; set; }
        public string Url { get; set; }

        public SedeConfigurada(Sede sede, string vertice, string url)
        {
            Sede = sede;
            Vertice = vertice;
            Url = url;
        }
    }

    // Lee la lista de sedes desde un archivo, para no dejar nombres de ciudades quemados en el código.
    public static class ConfiguracionRed
    {
        public static ListaDinamica<SedeConfigurada> CargarSedes(string ruta)
        {
            string json = ArchivoJson.Leer(ruta);
            if (json == null || json.Trim().Length == 0)
            {
                throw new FileNotFoundException("No se encontró la lista de sedes.", ruta);
            }

            List<SedeConfigDto> dtos = null;
            try
            {
                dtos = JsonSerializer.Deserialize<List<SedeConfigDto>>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("El archivo de sedes está dañado: " + ruta, ex);
            }
            if (dtos == null || dtos.Count == 0)
            {
                throw new InvalidDataException("El archivo de sedes no tiene sedes: " + ruta);
            }

            ListaDinamica<SedeConfigurada> sedes = new ListaDinamica<SedeConfigurada>();
            TablaHash<SedeConfigurada> porCodigo = new TablaHash<SedeConfigurada>();
            for (int i = 0; i < dtos.Count; i++)
            {
                SedeConfigDto dto = dtos[i];
                if (dto == null || dto.Codigo == null || dto.Codigo.Trim().Length == 0)
                {
                    throw new InvalidDataException("Hay una sede sin código en: " + ruta);
                }
                string codigo = dto.Codigo.Trim().ToUpperInvariant();
                if (porCodigo.Contiene(codigo) == true)
                {
                    throw new InvalidDataException("La sede " + codigo + " está repetida en: " + ruta);
                }

                string nombre = dto.Nombre;
                if (nombre == null || nombre.Trim().Length == 0)
                {
                    nombre = codigo;
                }
                string ubicacion = dto.Ubicacion;
                if (ubicacion == null)
                {
                    ubicacion = "";
                }
                string vertice = dto.Vertice;
                if (vertice == null || vertice.Trim().Length == 0)
                {
                    vertice = nombre;
                }
                string url = dto.Url;
                if (url == null)
                {
                    url = "";
                }

                SedeConfigurada sede = new SedeConfigurada(new Sede(codigo, nombre, ubicacion), vertice, url);
                porCodigo.Insertar(codigo, sede);
                sedes.Agregar(sede);
            }
            return sedes;
        }

        // Devuelve null si el código no está en la lista.
        public static SedeConfigurada Buscar(ListaDinamica<SedeConfigurada> sedes, string codigo)
        {
            if (sedes == null || codigo == null)
            {
                return null;
            }
            string buscado = codigo.Trim().ToUpperInvariant();
            for (int i = 0; i < sedes.Cantidad; i++)
            {
                if (sedes.Obtener(i).Sede.Codigo == buscado)
                {
                    return sedes.Obtener(i);
                }
            }
            return null;
        }
    }
}
