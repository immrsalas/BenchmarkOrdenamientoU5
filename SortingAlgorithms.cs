using System;
using System.Collections.Generic;
using System.Text;

namespace BenchmarkOrdenamientoU5
{
    public static class SortingAlgorithms
    {
        // ==========================================
        // 1. GENERADOR DE ESCENARIOS DE PRUEBA
        // ==========================================
        public static int[] GenerarDatos(int cantidad, string escenario)
        {
            int[] datos = new int[cantidad];
            Random rnd = new Random(42); // Semilla fija para reproducibilidad

            for (int i = 0; i < cantidad; i++)
            {
                datos[i] = rnd.Next(1, 1000000);
            }

            if (escenario == "Ordenado")
            {
                Array.Sort(datos);
            }
            else if (escenario == "Inverso")
            {
                Array.Sort(datos);
                Array.Reverse(datos);
            }

            return datos;
        }

        // ==========================================
        // 2. ORDENAMIENTO BURBUJA (Bubble Sort)
        // ==========================================
        public static void Burbuja(int[] arr)
        {
            int n = arr.Length;
            bool intercambiado;

            for (int i = 0; i < n - 1; i++)
            {
                intercambiado = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        intercambiado = true;
                    }
                }
                // Optimización: si no hubo intercambios, ya está ordenado
                if (!intercambiado) break;
            }
        }

        // ==========================================
        // 3. QUICKSORT (Con pivote medio para evitar StackOverflow en ordenados/inversos)
        // ==========================================
        public static void QuickSort(int[] arr)
        {
            QuickSortRecursivo(arr, 0, arr.Length - 1);
        }

        private static void QuickSortRecursivo(int[] arr, int izquierda, int derecha)
        {
            int i = izquierda;
            int j = derecha;
            int pivote = arr[(izquierda + derecha) / 2];

            while (i <= j)
            {
                while (arr[i] < pivote) i++;
                while (arr[j] > pivote) j--;

                if (i <= j)
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                    i++;
                    j--;
                }
            }

            if (izquierda < j) QuickSortRecursivo(arr, izquierda, j);
            if (i < derecha) QuickSortRecursivo(arr, i, derecha);
        }

        // ==========================================
        // 4. SHELLSORT
        // ==========================================
        public static void ShellSort(int[] arr)
        {
            int n = arr.Length;

            for (int brecha = n / 2; brecha > 0; brecha /= 2)
            {
                for (int i = brecha; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= brecha && arr[j - brecha] > temp; j -= brecha)
                    {
                        arr[j] = arr[j - brecha];
                    }
                    arr[j] = temp;
                }
            }
        }

        // ==========================================
        // 5. RADIX SORT (Base 10 - LSD)
        // ==========================================
        public static void RadixSort(int[] arr)
        {
            if (arr.Length == 0) return;

            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max) max = arr[i];
            }

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                CountingSortPorDigito(arr, exp);
            }
        }

        private static void CountingSortPorDigito(int[] arr, int exp)
        {
            int n = arr.Length;
            int[] salida = new int[n];
            int[] conteo = new int[10];

            for (int i = 0; i < n; i++)
                conteo[(arr[i] / exp) % 10]++;

            for (int i = 1; i < 10; i++)
                conteo[i] += conteo[i - 1];

            for (int i = n - 1; i >= 0; i--)
            {
                int digito = (arr[i] / exp) % 10;
                salida[conteo[digito] - 1] = arr[i];
                conteo[digito]--;
            }

            for (int i = 0; i < n; i++)
                arr[i] = salida[i];
        }
    }
}