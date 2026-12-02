using System;

namespace ConviTEC.Estructuras
{
    public class ListaDinamica<T>
    {
        private T[] datos;
        private int cantidad;

        public ListaDinamica()
        {
            datos = new T[4];
            cantidad = 0;
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public bool EstaVacia()
        {
            return cantidad == 0;
        }

        public void Agregar(T elemento)
        {
            if (cantidad == datos.Length)
            {
                Redimensionar();
            }
            datos[cantidad] = elemento;
            cantidad++;
        }

        public T Obtener(int indice)
        {
            ValidarIndice(indice);
            return datos[indice];
        }

        public void Establecer(int indice, T elemento)
        {
            ValidarIndice(indice);
            datos[indice] = elemento;
        }

        public int BuscarIndice(T elemento)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (object.Equals(datos[i], elemento) == true)
                {
                    return i;
                }
            }
            return -1;
        }

        public void EliminarEn(int indice)
        {
            ValidarIndice(indice);
            for (int i = indice; i < cantidad - 1; i++)
            {
                datos[i] = datos[i + 1];
            }
            cantidad--;
            datos[cantidad] = default(T);
        }

        private void ValidarIndice(int indice)
        {
            if (indice < 0 || indice >= cantidad)
            {
                throw new ArgumentOutOfRangeException("indice", "El índice está fuera de rango.");
            }
        }

        private void Redimensionar()
        {
            T[] nuevo = new T[datos.Length * 2];
            for (int i = 0; i < cantidad; i++)
            {
                nuevo[i] = datos[i];
            }
            datos = nuevo;
        }
    }
}
