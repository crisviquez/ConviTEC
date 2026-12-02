using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Modelo;

namespace ConviTEC.Tests
{
    // Datos compartidos por las pruebas de grafo, recorridos y mensajería.
    public static class RedDePrueba
    {
        // Las 15 rutas de la tabla del enunciado.
        public const string RutasTabla = @"[
  { ""Origen"": ""Liberia (Sede)"", ""Destino"": ""Cañas"", ""Ruta"": ""R01"", ""Tiempo"": 65 },
  { ""Origen"": ""Puntarenas"", ""Destino"": ""Orotina"", ""Ruta"": ""R02"", ""Tiempo"": 45 },
  { ""Origen"": ""Puntarenas"", ""Destino"": ""Alajuela (Sede)"", ""Ruta"": ""R03"", ""Tiempo"": 80 },
  { ""Origen"": ""Orotina"", ""Destino"": ""Alajuela (Sede)"", ""Ruta"": ""R04"", ""Tiempo"": 55 },
  { ""Origen"": ""Alajuela (Sede)"", ""Destino"": ""San José (Sede)"", ""Ruta"": ""R05"", ""Tiempo"": 35 },
  { ""Origen"": ""Alajuela (Sede)"", ""Destino"": ""Heredia"", ""Ruta"": ""R06"", ""Tiempo"": 20 },
  { ""Origen"": ""San José (Sede)"", ""Destino"": ""Heredia"", ""Ruta"": ""R07"", ""Tiempo"": 20 },
  { ""Origen"": ""San José (Sede)"", ""Destino"": ""Cartago"", ""Ruta"": ""R08"", ""Tiempo"": 45 },
  { ""Origen"": ""Cartago"", ""Destino"": ""Paraíso"", ""Ruta"": ""R09"", ""Tiempo"": 15 },
  { ""Origen"": ""Paraíso"", ""Destino"": ""Turrialba"", ""Ruta"": ""R10"", ""Tiempo"": 45 },
  { ""Origen"": ""San José (Sede)"", ""Destino"": ""Guápiles"", ""Ruta"": ""R11"", ""Tiempo"": 70 },
  { ""Origen"": ""Guápiles"", ""Destino"": ""Siquirres"", ""Ruta"": ""R12"", ""Tiempo"": 55 },
  { ""Origen"": ""Siquirres"", ""Destino"": ""Limón (Sede)"", ""Ruta"": ""R13"", ""Tiempo"": 65 },
  { ""Origen"": ""Turrialba"", ""Destino"": ""Limón (Sede)"", ""Ruta"": ""R14"", ""Tiempo"": 75 },
  { ""Origen"": ""Guápiles"", ""Destino"": ""Turrialba"", ""Ruta"": ""R15"", ""Tiempo"": 80 }
]";

        public static Grafo CrearGrafo()
        {
            Grafo grafo = Grafo.CargarDesdeTexto(RutasTabla);
            grafo.RegistrarAlias("LIB", "Liberia (Sede)");
            grafo.RegistrarAlias("ALA", "Alajuela (Sede)");
            grafo.RegistrarAlias("SJO", "San José (Sede)");
            grafo.RegistrarAlias("LIM", "Limón (Sede)");
            return grafo;
        }

        public static Producto Leche()
        {
            return new Producto("LEC01", "Leche", "Leche 1L", "Lácteos", 1250m);
        }

        public static Producto Cafe()
        {
            return new Producto("CAF01", "Café", "Café 500g", "Bebidas", 3500m);
        }

        public static Producto Agua()
        {
            return new Producto("AGU01", "Agua", "Agua 600ml", "Bebidas", 800m);
        }

        public static Pedido CrearPedido(string id, string origen, string destino, decimal monto)
        {
            Pedido pedido = new Pedido(id, origen, destino);
            pedido.Detalles.Agregar(new DetallePedido("AGU01", 1, monto));
            return pedido;
        }

        public static ListaDinamica<string> CodigosRed()
        {
            ListaDinamica<string> codigos = new ListaDinamica<string>();
            codigos.Agregar("LIB");
            codigos.Agregar("SJO");
            codigos.Agregar("ALA");
            return codigos;
        }
    }
}
