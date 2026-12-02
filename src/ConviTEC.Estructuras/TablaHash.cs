using System;

namespace ConviTEC.Estructuras
{
    public class TablaHash<TValor>
    {
        private ListaDinamica<EntradaHash<TValor>>[] cubetas;
        private int cantidad;

        public TablaHash() : this(16)
        {
        }

        public TablaHash(int capacidad)
        {
            if (capacidad <= 0)
            {
                throw new ArgumentException("La capacidad debe ser mayor que cero.", "capacidad");
            }
            cubetas = new ListaDinamica<EntradaHash<TValor>>[capacidad];
            for (int i = 0; i < capacidad; i++)
            {
                cubetas[i] = new ListaDinamica<EntradaHash<TValor>>();
            }
            cantidad = 0;
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public void Insertar(string clave, TValor valor)
        {
            ValidarClave(clave);
            ListaDinamica<EntradaHash<TValor>> cubeta = cubetas[CalcularIndice(clave)];
            int posicion = BuscarPosicion(cubeta, clave);
            if (posicion >= 0)
            {
                cubeta.Obtener(posicion).Valor = valor;
            }
            else
            {
                cubeta.Agregar(new EntradaHash<TValor>(clave, valor));
                cantidad++;
            }
        }

        // Devuelve default (null en clases) si la clave no existe.
        public TValor Obtener(string clave)
        {
            ValidarClave(clave);
            ListaDinamica<EntradaHash<TValor>> cubeta = cubetas[CalcularIndice(clave)];
            int posicion = BuscarPosicion(cubeta, clave);
            if (posicion >= 0)
            {
                return cubeta.Obtener(posicion).Valor;
            }
            return default(TValor);
        }

        public bool Contiene(string clave)
        {
            ValidarClave(clave);
            ListaDinamica<EntradaHash<TValor>> cubeta = cubetas[CalcularIndice(clave)];
            return BuscarPosicion(cubeta, clave) >= 0;
        }

        public bool Eliminar(string clave)
        {
            ValidarClave(clave);
            ListaDinamica<EntradaHash<TValor>> cubeta = cubetas[CalcularIndice(clave)];
            int posicion = BuscarPosicion(cubeta, clave);
            if (posicion < 0)
            {
                return false;
            }
            cubeta.EliminarEn(posicion);
            cantidad--;
            return true;
        }

        private int CalcularIndice(string clave)
        {
            int hash = 0;
            for (int i = 0; i < clave.Length; i++)
            {
                hash = hash * 31 + clave[i];
            }
            return (hash & 0x7FFFFFFF) % cubetas.Length;
        }

        private int BuscarPosicion(ListaDinamica<EntradaHash<TValor>> cubeta, string clave)
        {
            for (int i = 0; i < cubeta.Cantidad; i++)
            {
                if (cubeta.Obtener(i).Clave == clave)
                {
                    return i;
                }
            }
            return -1;
        }

        private void ValidarClave(string clave)
        {
            if (clave == null || clave.Length == 0)
            {
                throw new ArgumentException("La clave no puede estar vacía.", "clave");
            }
        }
    }
}
