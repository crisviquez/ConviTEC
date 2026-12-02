using System;

namespace ConviTEC.Estructuras
{
    public class Pila<T>
    {
        private ListaDinamica<T> elementos;

        public Pila()
        {
            elementos = new ListaDinamica<T>();
        }

        public int Cantidad
        {
            get { return elementos.Cantidad; }
        }

        public bool EstaVacia()
        {
            return elementos.EstaVacia();
        }

        public void Apilar(T elemento)
        {
            elementos.Agregar(elemento);
        }

        public T Desapilar()
        {
            if (elementos.EstaVacia())
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
            T tope = elementos.Obtener(elementos.Cantidad - 1);
            elementos.EliminarEn(elementos.Cantidad - 1);
            return tope;
        }

        public T Tope()
        {
            if (elementos.EstaVacia())
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
            return elementos.Obtener(elementos.Cantidad - 1);
        }
    }
}
