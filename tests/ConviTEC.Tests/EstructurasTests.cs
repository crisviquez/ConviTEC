using System;
using ConviTEC.Estructuras;
using Xunit;

namespace ConviTEC.Tests
{
    public class EstructurasTests
    {
        [Fact]
        public void ListaDinamica_AgregaYObtieneElementos()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            for (int i = 0; i < 10; i++)
            {
                lista.Agregar(i);
            }
            Assert.Equal(10, lista.Cantidad);
            Assert.Equal(9, lista.Obtener(9));
        }

        [Fact]
        public void ListaDinamica_IndiceInvalidoLanzaError()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            bool lanzo = false;
            try
            {
                lista.Obtener(0);
            }
            catch (ArgumentOutOfRangeException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Pila_SigueOrdenLIFO()
        {
            Pila<string> pila = new Pila<string>();
            pila.Apilar("a");
            pila.Apilar("b");
            Assert.Equal("b", pila.Desapilar());
            Assert.Equal("a", pila.Desapilar());
            Assert.True(pila.EstaVacia());
        }

        [Fact]
        public void Cola_SigueOrdenFIFO()
        {
            Cola<string> cola = new Cola<string>();
            cola.Encolar("a");
            cola.Encolar("b");
            Assert.Equal("a", cola.Desencolar());
            Assert.Equal("b", cola.Frente());
        }

        [Fact]
        public void TablaHash_InsertaObtieneYActualizaDuplicados()
        {
            TablaHash<int> tabla = new TablaHash<int>();
            tabla.Insertar("CAF01", 5);
            tabla.Insertar("CAF01", 7);
            Assert.Equal(7, tabla.Obtener("CAF01"));
            Assert.Equal(1, tabla.Cantidad);
            Assert.Equal(0, tabla.Obtener("NOEXISTE"));
        }

        [Fact]
        public void ArbolAVL_MantieneOrdenEnRecorrido()
        {
            ArbolAVL<string> arbol = new ArbolAVL<string>();
            arbol.Insertar("C", "tercero");
            arbol.Insertar("A", "primero");
            arbol.Insertar("B", "segundo");
            arbol.Insertar("D", "cuarto");
            ListaDinamica<string> orden = arbol.ObtenerValoresEnOrden();
            Assert.Equal("primero", orden.Obtener(0));
            Assert.Equal("cuarto", orden.Obtener(3));
            Assert.Equal("segundo", arbol.Buscar("B"));
        }

        [Fact]
        public void MergeSort_OrdenaListaConDuplicados()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            lista.Agregar(5);
            lista.Agregar(1);
            lista.Agregar(5);
            lista.Agregar(3);
            MergeSort.Ordenar(lista);
            Assert.Equal(1, lista.Obtener(0));
            Assert.Equal(3, lista.Obtener(1));
            Assert.Equal(5, lista.Obtener(2));
            Assert.Equal(5, lista.Obtener(3));
        }
    }
}
