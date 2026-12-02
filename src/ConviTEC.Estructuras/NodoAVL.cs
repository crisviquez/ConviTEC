namespace ConviTEC.Estructuras
{
    public class NodoAVL<TValor>
    {
        public string Clave { get; set; }
        public TValor Valor { get; set; }
        public NodoAVL<TValor> Izquierda { get; set; }
        public NodoAVL<TValor> Derecha { get; set; }
        public int Altura { get; set; }

        public NodoAVL(string clave, TValor valor)
        {
            Clave = clave;
            Valor = valor;
            Altura = 1;
        }
    }
}
