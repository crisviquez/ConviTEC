using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace ConviTEC.Web.Servicios
{
    // Valores de appsettings.json que se pueden cambiar por línea de comandos,
    // por ejemplo: dotnet run --project src/ConviTEC.Web -- --Sede LIB --Transporte Http
    public class OpcionesSede
    {
        public string CodigoSede { get; set; }
        public string Transporte { get; set; }
        public string RabbitHost { get; set; }
        public string RabbitUsuario { get; set; }
        public string RabbitContrasena { get; set; }
        public string CarpetaDatos { get; set; }
        public string CarpetaEjemplos { get; set; }
        public string RutaSedes { get; set; }
        public string RutaGrafo { get; set; }
        public int TiempoEsperaMs { get; set; }

        public static OpcionesSede Leer(IConfiguration configuracion, string carpetaBase)
        {
            OpcionesSede opciones = new OpcionesSede();
            opciones.CodigoSede = Texto(configuracion, "Sede", "SJO").ToUpperInvariant();
            opciones.Transporte = Texto(configuracion, "Transporte", "RabbitMQ");
            opciones.RabbitHost = Texto(configuracion, "RabbitMQ:Host", "localhost");
            opciones.RabbitUsuario = Texto(configuracion, "RabbitMQ:Usuario", "guest");
            opciones.RabbitContrasena = Texto(configuracion, "RabbitMQ:Contrasena", "guest");
            opciones.CarpetaDatos = Ruta(carpetaBase, Texto(configuracion, "Archivos:Datos", "../../data"));
            opciones.CarpetaEjemplos = Ruta(carpetaBase, Texto(configuracion, "Archivos:Ejemplos", "../../datos_ejemplo"));
            opciones.RutaSedes = Ruta(carpetaBase, Texto(configuracion, "Archivos:Sedes", "../../datos_ejemplo/sedes.json"));
            opciones.RutaGrafo = Ruta(carpetaBase, Texto(configuracion, "Archivos:Rutas", "../../datos_ejemplo/rutas.json"));

            int espera = 8000;
            string textoEspera = configuracion["TiempoEsperaMs"];
            if (textoEspera != null)
            {
                int leido;
                if (int.TryParse(textoEspera, out leido) == true && leido > 0)
                {
                    espera = leido;
                }
            }
            opciones.TiempoEsperaMs = espera;
            return opciones;
        }

        private static string Texto(IConfiguration configuracion, string clave, string porDefecto)
        {
            string valor = configuracion[clave];
            if (valor == null || valor.Trim().Length == 0)
            {
                return porDefecto;
            }
            return valor.Trim();
        }

        private static string Ruta(string carpetaBase, string ruta)
        {
            if (Path.IsPathRooted(ruta) == true)
            {
                return ruta;
            }
            return Path.GetFullPath(Path.Combine(carpetaBase, ruta));
        }
    }
}
