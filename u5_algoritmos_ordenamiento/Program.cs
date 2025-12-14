using System;
using System.Collections.Generic;
using System.Linq;

namespace u5_algoritmos_ordenamiento
{
    class AlgoritmosOrdenamiento
    {
        // Contadores estáticos para métricas
        public static int ComparisonCount = 0;
        public static int SwapCount = 0;
        public static int Mezclas = 0;
        public static int Divisiones = 0;

        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ DE MÉTODOS DE ORDENAMIENTO ===");
                Console.WriteLine("1. Bubble Sort");
                Console.WriteLine("2. Insertion Sort");
                Console.WriteLine("3. Merge Sort (Recursivo)");
                Console.WriteLine("4. Shell Sort");
                Console.WriteLine("5. Counting Sort");
                Console.WriteLine("6. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                if (opcion == "6") break;

                // Generar un arreglo desordenado para la prueba
                int[] arregloOriginal = GenerarArregloAleatorio(10, 0, 50);

                // Mostrar arreglo original
                Console.WriteLine("\nArreglo Original:");
                ImprimirArreglo(arregloOriginal);

                // Resetear contadores antes de ordenar
                ResetContadores();

                // Copia del arreglo para no perder el original si quisieramos reusarlo
                int[] arregloParaOrdenar = (int[])arregloOriginal.Clone();

                // Medir tiempo (opcional, pero útil)
                var watch = System.Diagnostics.Stopwatch.StartNew();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\nEjecutando Bubble Sort...");
                        BubbleSort(arregloParaOrdenar);
                        break;
                    case "2":
                        Console.WriteLine("\nEjecutando Insertion Sort...");
                        InsertSort(arregloParaOrdenar);
                        break;
                    case "3":
                        Console.WriteLine("\nEjecutando Merge Sort...");
                        // Merge Sort trabaja con List<int> según tu código, convertimos:
                        List<int> lista = arregloParaOrdenar.ToList();
                        SortRecursivo(lista);
                        arregloParaOrdenar = lista.ToArray(); // Regresamos a array para imprimir
                        break;
                    case "4":
                        Console.WriteLine("\nEjecutando Shell Sort...");
                        ShellSort(arregloParaOrdenar);
                        break;
                    case "5":
                        Console.WriteLine("\nEjecutando Counting Sort...");
                        CountingSort(arregloParaOrdenar);
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        continue;
                }

                watch.Stop();

                // Mostrar resultados
                Console.WriteLine("\nArreglo Ordenado:");
                ImprimirArreglo(arregloParaOrdenar);

                Console.WriteLine("\n--- Estadísticas ---");
                Console.WriteLine($"Tiempo: {watch.ElapsedMilliseconds} ms");
                Console.WriteLine($"Comparaciones: {ComparisonCount}");
                Console.WriteLine($"Intercambios (Swaps/Movs): {SwapCount}");
                if (opcion == "3")
                {
                    Console.WriteLine($"Divisiones (Merge): {Divisiones}");
                    Console.WriteLine($"Mezclas (Merge): {Mezclas}");
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        // --- MÉTODOS AUXILIARES ---

        public static void ResetContadores()
        {
            ComparisonCount = 0;
            SwapCount = 0;
            Mezclas = 0;
            Divisiones = 0;
        }

        public static int[] GenerarArregloAleatorio(int tamano, int min, int max)
        {
            Random rnd = new Random();
            int[] arr = new int[tamano];
            for (int i = 0; i < tamano; i++)
            {
                arr[i] = rnd.Next(min, max + 1);
            }
            return arr;
        }

        public static void ImprimirArreglo(int[] array)
        {
            Console.WriteLine("[" + string.Join(", ", array) + "]");
        }

        // Método Exchange usado por Bubble Sort
        public static void Exchange(int[] array, int m, int n)
        {
            int temp = array[m];
            array[m] = array[n];
            array[n] = temp;
            SwapCount++;
        }

        // ---------------------------------------------------------
        // 5.2.1 Bubble Sort
        // ---------------------------------------------------------
        public static void BubbleSort(int[] array)
        {
            int n = array.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++) // controla las pasadas
            {
                swapped = false; // bandera para detectar si hubo intercambios

                for (int j = 0; j < n - i - 1; j++)
                {
                    ComparisonCount++;
                    if (array[j] > array[j + 1])
                    {
                        Exchange(array, j, j + 1);
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        // ---------------------------------------------------------
        // 5.2.2 Insertion Sort
        // ---------------------------------------------------------
        public static void InsertSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int actual = array[i];
                int j = i - 1;

                while (j >= 0)
                {
                    ComparisonCount++;
                    if (array[j] > actual)
                    {
                        array[j + 1] = array[j];
                        SwapCount++;
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }
                array[j + 1] = actual;
            }
        }

        // ---------------------------------------------------------
        // 5.2.3 Merge Sort
        // ---------------------------------------------------------
        public static void Merge(List<int> myList, List<int> left, List<int> right)
        {
            Mezclas++;
            int i = 0; // índice izquierda
            int j = 0; // índice derecha
            int k = 0; // índice destino

            // 1. Comparar y escribir el menor en destino
            while (i < left.Count && j < right.Count)
            {
                ComparisonCount++;  // contar comparación
                if (left[i] < right[j])
                {
                    myList[k] = left[i];
                    //MoveCount++;
                    i++;
                }
                else
                {
                    myList[k] = right[j];
                    //MoveCount++;
                    j++;
                }
                k++;
            }

            // 2. Si sobran elementos en izquierda
            while (i < left.Count)
            {
                myList[k] = left[i];
                //MoveCount++;
                i++;
                k++;
            }

            // 3. Si sobran elementos en derecha
            while (j < right.Count)
            {
                myList[k] = right[j];
                //MoveCount++;
                j++;
                k++;
            }
        }

        // MERGE SORT RECURSIVO (Hecho static para llamar desde main)
        public static void SortRecursivo(List<int> myList)
        {
            if (myList.Count <= 1)
                return;

            Divisiones++;

            int mid = myList.Count / 2;

            List<int> leftHalf = new List<int>(myList.GetRange(0, mid));
            List<int> rightHalf = new List<int>(myList.GetRange(mid, myList.Count - mid));

            // Ordenar mitades
            SortRecursivo(leftHalf);
            SortRecursivo(rightHalf);

            // Combinar usando merge (i, j, k)
            Merge(myList, leftHalf, rightHalf);
        }

        // ---------------------------------------------------------
        // 5.2.4 Shell Sort
        // ---------------------------------------------------------
        public static void ShellSort(int[] arr)
        {
            int n = arr.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j = i;

                    ComparisonCount++; // Conteo aproximado de entrada al while
                    while (j >= gap && arr[j - gap] > temp)
                    {
                        ComparisonCount++; // Conteo dentro del loop
                        arr[j] = arr[j - gap];
                        SwapCount++; // Movimiento considerado como swap/desplazamiento
                        j -= gap;
                    }

                    arr[j] = temp;
                }
            }
        }

        // ---------------------------------------------------------
        // 5.2.5 Counting Sort
        // ---------------------------------------------------------
        public static void CountingSort(int[] arr)
        {
            int n = arr.Length;

            // Obtener el valor máximo para definir el rango
            int max = arr[0];
            for (int i = 1; i < n; i++)
            {
                ComparisonCount++;
                if (arr[i] > max)
                    max = arr[i];
            }

            int[] count = new int[max + 1];
            int[] output = new int[n];

            // Conteo de ocurrencias
            for (int i = 0; i < n; i++)
            {
                count[arr[i]]++;
                // ComparisonCount++; // Counting sort no suele basarse en comparaciones directas, pero se puede contar acceso
            }

            // Conteo acumulado
            for (int i = 1; i <= max; i++)
            {
                count[i] += count[i - 1];
            }

            // Construcción del arreglo ordenado
            for (int i = n - 1; i >= 0; i--)
            {
                output[count[arr[i]] - 1] = arr[i];
                count[arr[i]]--;
                SwapCount++; // Consideramos escritura en output como movimiento
            }

            // Copiar al arreglo original
            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];
                SwapCount++;
            }
        }
    }
}