using System;

namespace ConviTEC.Estructuras
{
    // Árbol binario de búsqueda balanceado (AVL) con claves de texto.
    // Se usa para el catálogo: búsqueda en O(log n) garantizada.
    public class ArbolAVL<TValor>
    {
        private NodoAVL<TValor> raiz;
        private int cantidad;

        public ArbolAVL()
        {
            raiz = null;
            cantidad = 0;
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public int Altura
        {
            get { return ObtenerAltura(raiz); }
        }

        // Si la clave ya existe, se reemplaza su valor (no se duplica).
        public void Insertar(string clave, TValor valor)
        {
            ValidarClave(clave);
            raiz = InsertarNodo(raiz, clave, valor);
        }

        // Devuelve default (null en clases) si la clave no existe.
        public TValor Buscar(string clave)
        {
            ValidarClave(clave);
            NodoAVL<TValor> actual = raiz;
            while (actual != null)
            {
                int comparacion = string.CompareOrdinal(clave, actual.Clave);
                if (comparacion == 0)
                {
                    return actual.Valor;
                }
                if (comparacion < 0)
                {
                    actual = actual.Izquierda;
                }
                else
                {
                    actual = actual.Derecha;
                }
            }
            return default(TValor);
        }

        public ListaDinamica<TValor> ObtenerValoresEnOrden()
        {
            ListaDinamica<TValor> resultado = new ListaDinamica<TValor>();
            RecorrerEnOrden(raiz, resultado);
            return resultado;
        }

        private void RecorrerEnOrden(NodoAVL<TValor> nodo, ListaDinamica<TValor> resultado)
        {
            if (nodo == null)
            {
                return;
            }
            RecorrerEnOrden(nodo.Izquierda, resultado);
            resultado.Agregar(nodo.Valor);
            RecorrerEnOrden(nodo.Derecha, resultado);
        }

        private NodoAVL<TValor> InsertarNodo(NodoAVL<TValor> nodo, string clave, TValor valor)
        {
            if (nodo == null)
            {
                cantidad++;
                return new NodoAVL<TValor>(clave, valor);
            }

            int comparacion = string.CompareOrdinal(clave, nodo.Clave);
            if (comparacion < 0)
            {
                nodo.Izquierda = InsertarNodo(nodo.Izquierda, clave, valor);
            }
            else if (comparacion > 0)
            {
                nodo.Derecha = InsertarNodo(nodo.Derecha, clave, valor);
            }
            else
            {
                nodo.Valor = valor;
                return nodo;
            }

            ActualizarAltura(nodo);
            return Balancear(nodo);
        }

        private NodoAVL<TValor> Balancear(NodoAVL<TValor> nodo)
        {
            int balance = ObtenerAltura(nodo.Izquierda) - ObtenerAltura(nodo.Derecha);

            if (balance > 1)
            {
                if (ObtenerAltura(nodo.Izquierda.Izquierda) < ObtenerAltura(nodo.Izquierda.Derecha))
                {
                    nodo.Izquierda = RotarIzquierda(nodo.Izquierda);
                }
                return RotarDerecha(nodo);
            }

            if (balance < -1)
            {
                if (ObtenerAltura(nodo.Derecha.Derecha) < ObtenerAltura(nodo.Derecha.Izquierda))
                {
                    nodo.Derecha = RotarDerecha(nodo.Derecha);
                }
                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        private NodoAVL<TValor> RotarDerecha(NodoAVL<TValor> y)
        {
            NodoAVL<TValor> x = y.Izquierda;
            NodoAVL<TValor> subarbolB = x.Derecha;

            x.Derecha = y;
            y.Izquierda = subarbolB;

            ActualizarAltura(y);
            ActualizarAltura(x);
            return x;
        }

        private NodoAVL<TValor> RotarIzquierda(NodoAVL<TValor> x)
        {
            NodoAVL<TValor> y = x.Derecha;
            NodoAVL<TValor> subarbolB = y.Izquierda;

            y.Izquierda = x;
            x.Derecha = subarbolB;

            ActualizarAltura(x);
            ActualizarAltura(y);
            return y;
        }

        private int ObtenerAltura(NodoAVL<TValor> nodo)
        {
            if (nodo == null)
            {
                return 0;
            }
            return nodo.Altura;
        }

        private void ActualizarAltura(NodoAVL<TValor> nodo)
        {
            nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierda), ObtenerAltura(nodo.Derecha));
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
