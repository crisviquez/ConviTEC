using System;
using ConviTEC.Estructuras;
using Xunit;

namespace ConviTEC.Tests
{
    public class EstructurasCasosTests
    {
        [Fact]
        public void Pila_Vacia_DesapilarYTopeLanzanError()
        {
            Pila<int> pila = new Pila<int>();
            bool lanzoDesapilar = false;
            bool lanzoTope = false;
            try
            {
                pila.Desapilar();
            }
            catch (InvalidOperationException)
            {
                lanzoDesapilar = true;
            }
            try
            {
                pila.Tope();
            }
            catch (InvalidOperationException)
            {
                lanzoTope = true;
            }
            Assert.True(lanzoDesapilar);
            Assert.True(lanzoTope);
        }

        [Fact]
        public void Cola_Vacia_DesencolarYFrenteLanzanError()
        {
            Cola<int> cola = new Cola<int>();
            bool lanzoDesencolar = false;
            bool lanzoFrente = false;
            try
            {
                cola.Desencolar();
            }
            catch (InvalidOperationException)
            {
                lanzoDesencolar = true;
            }
            try
            {
                cola.Frente();
            }
            catch (InvalidOperationException)
            {
                lanzoFrente = true;
            }
            Assert.True(lanzoDesencolar);
            Assert.True(lanzoFrente);
        }

        [Fact]
        public void TablaHash_ContieneYEliminar_ExistenteEInexistente()
        {
            TablaHash<int> tabla = new TablaHash<int>();
            tabla.Insertar("A", 1);

            Assert.True(tabla.Contiene("A"));
            Assert.False(tabla.Contiene("B"));
            Assert.False(tabla.Eliminar("B"));
            Assert.True(tabla.Eliminar("A"));
            Assert.Equal(0, tabla.Cantidad);
            Assert.False(tabla.Contiene("A"));
        }

        [Fact]
        public void TablaHash_ClaveVacia_LanzaError()
        {
            TablaHash<int> tabla = new TablaHash<int>();
            bool lanzo = false;
            try
            {
                tabla.Insertar("", 1);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void TablaHash_CapacidadInvalida_LanzaError()
        {
            bool lanzo = false;
            try
            {
                TablaHash<int> tabla = new TablaHash<int>(0);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void TablaHash_MuchasClaves_NoPierdeNinguna()
        {
            TablaHash<int> tabla = new TablaHash<int>();
            for (int i = 0; i < 200; i++)
            {
                tabla.Insertar("K" + i, i + 1);
            }
            Assert.Equal(200, tabla.Cantidad);
            Assert.Equal(1, tabla.Obtener("K0"));
            Assert.Equal(200, tabla.Obtener("K199"));
        }

        [Fact]
        public void ArbolAVL_ClaveVacia_LanzaError()
        {
            ArbolAVL<string> arbol = new ArbolAVL<string>();
            bool lanzo = false;
            try
            {
                arbol.Insertar("", "x");
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void ArbolAVL_Vacio_BuscarDevuelveNullYRecorridoVacio()
        {
            ArbolAVL<string> arbol = new ArbolAVL<string>();
            Assert.Null(arbol.Buscar("A"));
            Assert.Equal(0, arbol.Cantidad);
            Assert.Equal(0, arbol.ObtenerValoresEnOrden().Cantidad);
        }

        [Fact]
        public void ArbolAVL_ClaveDuplicada_ReemplazaValorSinDuplicar()
        {
            ArbolAVL<string> arbol = new ArbolAVL<string>();
            arbol.Insertar("A", "uno");
            arbol.Insertar("A", "dos");
            Assert.Equal(1, arbol.Cantidad);
            Assert.Equal("dos", arbol.Buscar("A"));
        }

        [Fact]
        public void ArbolAVL_ClavesEnOrden_QuedaBalanceado()
        {
            ArbolAVL<int> arbol = new ArbolAVL<int>();
            for (int i = 0; i < 1000; i++)
            {
                arbol.Insertar("K" + i.ToString("D4"), i);
            }
            Assert.Equal(1000, arbol.Cantidad);
            // Un AVL de 1000 nodos mide como máximo 14 de altura; una lista enlazada mediría 1000.
            Assert.True(arbol.Altura <= 15);
            Assert.Equal(999, arbol.Buscar("K0999"));
        }

        [Fact]
        public void MergeSort_ListaVaciaYUnElemento_NoCambia()
        {
            ListaDinamica<int> vacia = new ListaDinamica<int>();
            MergeSort.Ordenar(vacia);
            Assert.Equal(0, vacia.Cantidad);

            ListaDinamica<int> una = new ListaDinamica<int>();
            una.Agregar(7);
            MergeSort.Ordenar(una);
            Assert.Equal(7, una.Obtener(0));
        }

        [Fact]
        public void MergeSort_YaOrdenadaYInversa_QuedaOrdenada()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            for (int i = 10; i > 0; i--)
            {
                lista.Agregar(i);
            }
            MergeSort.Ordenar(lista);
            for (int i = 0; i < 10; i++)
            {
                Assert.Equal(i + 1, lista.Obtener(i));
            }
            MergeSort.Ordenar(lista);
            Assert.Equal(1, lista.Obtener(0));
            Assert.Equal(10, lista.Obtener(9));
        }

        [Fact]
        public void MergeSort_ListaNula_LanzaError()
        {
            bool lanzo = false;
            try
            {
                MergeSort.Ordenar<int>(null);
            }
            catch (ArgumentNullException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }
    }
}
