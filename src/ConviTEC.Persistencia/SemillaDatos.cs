using System;
using System.IO;

namespace ConviTEC.Persistencia
{
    // Deja un inventario de ejemplo en la carpeta de una sede que aún no tiene datos.
    public static class SemillaDatos
    {
        // Devuelve true si copió el inventario; false si la sede ya tenía datos o no hay ejemplo.
        public static bool SembrarInventario(string carpetaSede, string carpetaEjemplo)
        {
            if (carpetaSede == null || carpetaSede.Length == 0)
            {
                throw new ArgumentException("La carpeta de la sede no puede estar vacía.", "carpetaSede");
            }
            if (carpetaEjemplo == null || carpetaEjemplo.Length == 0)
            {
                throw new ArgumentException("La carpeta de ejemplo no puede estar vacía.", "carpetaEjemplo");
            }

            AlmacenSede almacen = new AlmacenSede(carpetaSede);
            string actual = ArchivoJson.Leer(almacen.RutaInventario);
            if (actual != null && actual.Trim().Length > 0)
            {
                return false;
            }

            string ejemplo = ArchivoJson.Leer(Path.Combine(carpetaEjemplo, "inventario.json"));
            if (ejemplo == null || ejemplo.Trim().Length == 0)
            {
                return false;
            }

            ArchivoJson.Escribir(almacen.RutaInventario, ejemplo);
            return true;
        }
    }
}
