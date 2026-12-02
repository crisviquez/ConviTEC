using System;

namespace ConviTEC.Estructuras
{
    public class Cola<T>
    {
        private ListaDinamica<T> elementos;

        public Cola()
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

        public void Encolar(T elemento)
        {
            elementos.Agregar(elemento);
        }

        public T Desencolar()
        {
            if (elementos.EstaVacia())
            {
                throw new InvalidOperationException("La cola está vacía.");
            }
            T primero = elementos.Obtener(0);
            elementos.EliminarEn(0);
            return primero;
        }

        public T Frente()
        {
            if (elementos.EstaVacia())
            {
                throw new InvalidOperationException("La cola está vacía.");
            }
            return elementos.Obtener(0);
        }
    }
}
