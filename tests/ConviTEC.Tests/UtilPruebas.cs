using System;
using System.IO;

namespace ConviTEC.Tests
{
    public static class UtilPruebas
    {
        // Busca un archivo del repositorio subiendo desde la carpeta bin de las pruebas.
        public static string BuscarArchivoRepositorio(string relativo)
        {
            DirectoryInfo carpeta = new DirectoryInfo(AppContext.BaseDirectory);
            while (carpeta != null)
            {
                string ruta = Path.Combine(carpeta.FullName, relativo);
                if (File.Exists(ruta) == true)
                {
                    return ruta;
                }
                carpeta = carpeta.Parent;
            }
            throw new FileNotFoundException("No se encontró " + relativo);
        }
    }
}
