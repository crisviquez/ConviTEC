namespace ConviTEC.Estructuras
{
    public class EntradaHash<TValor>
    {
        public string Clave { get; set; }
        public TValor Valor { get; set; }

        public EntradaHash(string clave, TValor valor)
        {
            Clave = clave;
            Valor = valor;
        }
    }
}
