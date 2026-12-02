namespace ConviTEC.Modelo
{
    public class Sede
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }

        public Sede(string codigo, string nombre)
            : this(codigo, nombre, "")
        {
        }

        public Sede(string codigo, string nombre, string ubicacion)
        {
            Codigo = codigo;
            Nombre = nombre;
            Ubicacion = ubicacion;
        }
    }
}