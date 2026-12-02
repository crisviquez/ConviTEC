using System;

namespace ConviTEC.Estructuras
{
    // Ordenamiento propio (no usa Sort() ni bibliotecas externas).
    public static class MergeSort
    {
        public static void Ordenar<T>(ListaDinamica<T> lista) where T : IComparable<T>
        {
            if (lista == null)
            {
                throw new ArgumentNullException("lista");
            }

            int n = lista.Cantidad;
            if (n <= 1)
            {
                return;
            }

            T[] datos = new T[n];
            for (int i = 0; i < n; i++)
            {
                datos[i] = lista.Obtener(i);
            }

            T[] temporal = new T[n];
            OrdenarRango(datos, temporal, 0, n - 1);

            for (int i = 0; i < n; i++)
            {
                lista.Establecer(i, datos[i]);
            }
        }

        private static void OrdenarRango<T>(T[] datos, T[] temporal, int inicio, int fin) where T : IComparable<T>
        {
            if (inicio >= fin)
            {
                return;
            }
            int medio = (inicio + fin) / 2;
            OrdenarRango(datos, temporal, inicio, medio);
            OrdenarRango(datos, temporal, medio + 1, fin);
            Mezclar(datos, temporal, inicio, medio, fin);
        }

        private static void Mezclar<T>(T[] datos, T[] temporal, int inicio, int medio, int fin) where T : IComparable<T>
        {
            int i = inicio;
            int j = medio + 1;
            int k = inicio;

            while (i <= medio && j <= fin)
            {
                if (datos[i].CompareTo(datos[j]) <= 0)
                {
                    temporal[k] = datos[i];
                    i++;
                }
                else
                {
                    temporal[k] = datos[j];
                    j++;
                }
                k++;
            }

            while (i <= medio)
            {
                temporal[k] = datos[i];
                i++;
                k++;
            }

            while (j <= fin)
            {
                temporal[k] = datos[j];
                j++;
                k++;
            }

            for (int p = inicio; p <= fin; p++)
            {
                datos[p] = temporal[p];
            }
        }
    }
}
