using System;
using System.Collections.Generic;
using System.IO;

namespace LabWork2_3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("task 1");
            Console.Write("Enter total number of available rooms (n): ");
            int nRooms = int.Parse(Console.ReadLine());

            Console.Write("Enter number of students to place (k): ");
            int kStudents = int.Parse(Console.ReadLine());

            long level1Result = CalculateArrangements(nRooms, kStudents);
            Console.WriteLine($"Number of ways to place {kStudents} students in {nRooms} rooms: {level1Result}");



            Console.WriteLine("\ntask 2");
            Console.Write("Enter number of available letters (e.g., 11 for f-p): ");
            int nLetters = int.Parse(Console.ReadLine());

            Console.Write("Enter number of letters in cipher (e.g., 2): ");
            int kLetters = int.Parse(Console.ReadLine());

            Console.Write("Enter number of available digits (e.g., 10 for 0-9): ");
            int nDigits = int.Parse(Console.ReadLine());

            Console.Write("Enter number of digits in cipher (e.g., 3): ");
            int kDigits = int.Parse(Console.ReadLine());

            long letterArrangements = (long)Math.Pow(nLetters, kLetters);
            long digitArrangements = (long)Math.Pow(nDigits, kDigits);
            long totalCiphers = letterArrangements * digitArrangements;

            Console.WriteLine($"Total number of possible ciphers: {totalCiphers}");


            
            Console.WriteLine("\ntask 3");
            string filePath = "level3_output.txt";

            if (level1Result > 0 && level1Result <= 1000000)
            {
                Console.WriteLine($"Generating full list of arrangements and saving to {filePath}...");
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    int[] rooms = new int[nRooms];
                    for (int i = 0; i < nRooms; i++) rooms[i] = i + 1;

                    bool[] used = new bool[nRooms];
                    List<int> currentPlacement = new List<int>();

                    GenerateArrangements(rooms, kStudents, currentPlacement, used, sw);
                }
                Console.WriteLine("File successfully generated!");
            }
            else
            {
                Console.WriteLine($"Skipping file generation. The number of combinations ({level1Result}) is too large or invalid.");
            }

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }

        static long CalculateArrangements(int n, int k)
        {
            if (k > n || n < 0 || k < 0) return 0;

            long result = 1;
            for (int i = 0; i < k; i++)
            {
                result *= (n - i);
            }
            return result;
        }

        static void GenerateArrangements(int[] items, int k, List<int> current, bool[] used, StreamWriter sw)
        {
            if (current.Count == k)
            {
                sw.WriteLine(string.Join(" ", current));
                return;
            }

            for (int i = 0; i < items.Length; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    current.Add(items[i]);

                    GenerateArrangements(items, k, current, used, sw);

                    current.RemoveAt(current.Count - 1);
                    used[i] = false;
                }
            }
        }
    }
}