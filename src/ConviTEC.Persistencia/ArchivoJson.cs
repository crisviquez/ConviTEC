using System.IO;

namespace ConviTEC.Persistencia
{
    public static class ArchivoJson
    {
        // Devuelve null si el archivo no existe.
        public static string Leer(string ruta)
        {
            if (File.Exists(ruta) == false)
            {
                return null;
            }
            return File.ReadAllText(ruta);
        }

        // Escribe primero a un archivo temporal para no dejar el original a medias si algo falla.
        public static void Escribir(string ruta, string contenido)
        {
            string carpeta = Path.GetDirectoryName(ruta);
            if (carpeta != null && carpeta.Length > 0 && Directory.Exists(carpeta) == false)
            {
                Directory.CreateDirectory(carpeta);
            }

            string temporal = ruta + ".tmp";
            File.WriteAllText(temporal, contenido);
            File.Move(temporal, ruta, true);
        }
    }
}
