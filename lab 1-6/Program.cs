using System;
using System.Diagnostics;

namespace LabWork1_6
{
    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int N1 = 100;
            int N2 = 10000; 
            int N3 = 100000; 

            Console.WriteLine("task1");
            Console.WriteLine("Алгоритм: Оптимізоване бульбашкове сортування");
            RunLevel1(N1);
            RunLevel1(N2);
            RunLevel1(N3);

            Console.WriteLine("\ntask 2");
            Console.WriteLine("Алгоритми: Лінійний та Бінарний пошук");
            int searchTarget1 = GenerateRandomArray(N1)[N1 - 1];
            RunLevel2(N1, searchTarget1);

            int searchTarget2 = GenerateRandomArray(N2)[N2 - 1];
            RunLevel2(N2, searchTarget2);

            int searchTarget3 = GenerateRandomArray(N3)[N3 - 1];
            RunLevel2(N3, searchTarget3);

            Console.WriteLine("\ntask 3");
            Console.WriteLine("Вплив структурованості даних на час пошуку (N = 10000)");
            RunLevel3(10000);

            Console.ReadLine();
        }

        static int[] GenerateRandomArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = rnd.Next(1, size * 2);
            }
            return arr;
        }

        static void BubbleSortOptimized(int[] arr)
        {
            int n = arr.Length;
            bool swapped;
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        static int LinearSearch(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target) return i;
            }
            return -1;
        }

        static int BinarySearch(int[] arr, int target)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (arr[mid] == target) return mid;
                if (arr[mid] < target) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        // test functions for each level

        static void RunLevel1(int n)
        {
            int[] arr = GenerateRandomArray(n);
            Stopwatch sw = new Stopwatch();

            sw.Start();
            BubbleSortOptimized(arr);
            sw.Stop();

            Console.WriteLine($"N = {n,-10} | Час: {sw.Elapsed.TotalMilliseconds:F4} мс");
        }

        static void RunLevel2(int n, int target)
        {
            int[] arr = GenerateRandomArray(n);
            int[] sortedArr = (int[])arr.Clone();
            Array.Sort(sortedArr);

            Stopwatch sw = new Stopwatch();

            // linear search test
            sw.Restart();
            LinearSearch(arr, target);
            sw.Stop();
            double timeLinear = sw.Elapsed.TotalMilliseconds;

            // binary search test
            sw.Restart();
            BinarySearch(sortedArr, target);
            sw.Stop();
            double timeBinary = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine($"N = {n,-10} | Лінійний: {timeLinear:F6} мс | Бінарний: {timeBinary:F6} мс");
        }

        static void RunLevel3(int size)
        {
            int[] sortedArr = new int[size];
            for (int i = 0; i < size; i++) sortedArr[i] = i;

            Stopwatch sw = new Stopwatch();

            Console.WriteLine("-> Лінійний пошук:");

            sw.Restart(); LinearSearch(sortedArr, sortedArr[0]); sw.Stop();
            Console.WriteLine($"   Найкращий (перший ел-т): {sw.Elapsed.TotalMilliseconds:F6} мс");

            sw.Restart(); LinearSearch(sortedArr, sortedArr[size / 2]); sw.Stop();
            Console.WriteLine($"   Середній  (центр ел-т):  {sw.Elapsed.TotalMilliseconds:F6} мс");

            sw.Restart(); LinearSearch(sortedArr, sortedArr[size - 1]); sw.Stop();
            Console.WriteLine($"   Найгірший (останній ел-т): {sw.Elapsed.TotalMilliseconds:F6} мс");


            Console.WriteLine("\n-> Бінарний пошук:");

            sw.Restart(); BinarySearch(sortedArr, sortedArr[size / 2]); sw.Stop();
            Console.WriteLine($"   Найкращий (центр ел-т):    {sw.Elapsed.TotalMilliseconds:F6} мс");

            sw.Restart(); BinarySearch(sortedArr, sortedArr[0]); sw.Stop();
            Console.WriteLine($"   Найгірший (перший/останній): {sw.Elapsed.TotalMilliseconds:F6} мс");
        }
    }
}