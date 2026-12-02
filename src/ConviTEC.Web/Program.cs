using System;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace ConviTEC.Web
{
    // Cada ejecución levanta UNA sede (backend REST + frontend en wwwroot).
    // Ejemplo: dotnet run --project src/ConviTEC.Web -- --Sede LIB
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            OpcionesSede opciones = OpcionesSede.Leer(builder.Configuration, builder.Environment.ContentRootPath);

            ContextoSede contexto = null;
            try
            {
                contexto = ContextoSede.Crear(opciones);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("No se pudo iniciar la sede " + opciones.CodigoSede + ": " + ex.Message);
                Environment.ExitCode = 1;
                return;
            }

            // Si no se indicó --urls, se usa el puerto de la sede en sedes.json.
            if (builder.Configuration["urls"] == null)
            {
                builder.WebHost.UseUrls(contexto.DireccionEscucha());
            }

            builder.Services.AddSingleton(contexto);
            builder.Services.AddControllers();

            WebApplication app = builder.Build();
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.MapControllers();

            app.Lifetime.ApplicationStarted.Register(contexto.AlIniciar);
            app.Lifetime.ApplicationStopping.Register(contexto.AlCerrar);

            Console.WriteLine("ConviTEC - Sede " + contexto.Configuracion.Sede.Codigo + " (" + contexto.Configuracion.Sede.Nombre + ")");
            Console.WriteLine("Mensajería: " + contexto.EstadoMensajeria);
            Console.WriteLine("Abra en el navegador: " + contexto.Configuracion.Url);
            app.Run();
        }
    }
}
