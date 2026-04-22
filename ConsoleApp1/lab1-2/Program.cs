using System;

namespace LabWork1_2
{

    // class trapezoid

    public class Trapezoid
    {
        public double Ax { get; }
        public double Ay { get; }

        public double Bx { get; }
        public double By { get; }

        public double Cx { get; }
        public double Cy { get; }

        public double Dx { get; }
        public double Dy { get; }

        public Trapezoid(double ax, double ay, double bx, double by, double cx, double cy, double dx, double dy)
        {
            Ax = ax; Ay = ay;
            Bx = bx; By = by;
            Cx = cx; Cy = cy;
            Dx = dx; Dy = dy;
        }

        // generates random trapezoid
        public static Trapezoid GenerateRandom(Random rnd)
        {
            double ax = 0, ay = 0;
            double bx = rnd.Next(5, 15), by = 0; //AB

            double h = rnd.Next(3, 10);          //height

            double dx = rnd.Next(-5, 5), dy = h;
            double cx = dx + rnd.Next(3, 10), cy = h; //DC

            return new Trapezoid(ax, ay, bx, by, cx, cy, dx, dy);
        }

        public double GetPerimeter()
        {
            double ab = Math.Sqrt(Math.Pow(Bx - Ax, 2) + Math.Pow(By - Ay, 2));
            double bc = Math.Sqrt(Math.Pow(Cx - Bx, 2) + Math.Pow(Cy - By, 2));
            double cd = Math.Sqrt(Math.Pow(Dx - Cx, 2) + Math.Pow(Dy - Cy, 2));
            double da = Math.Sqrt(Math.Pow(Ax - Dx, 2) + Math.Pow(Ay - Dy, 2));
            return ab + bc + cd + da;
        }

        public double GetArea()
        {
            double ab = Math.Sqrt(Math.Pow(Bx - Ax, 2) + Math.Pow(By - Ay, 2));
            double cd = Math.Sqrt(Math.Pow(Dx - Cx, 2) + Math.Pow(Dy - Cy, 2));
            double h = Math.Abs(Cy - Ay);
            return ((ab + cd) / 2.0) * h;
        }

        public override string ToString()
        {
            return $"trapezoid: P={GetPerimeter():F2}, S={GetArea():F2} | coordinates: A({Ax},{Ay}) B({Bx},{By}) C({Cx},{Cy}) D({Dx},{Dy})";
        }
    }

    // hashtable class
    public class HashTable
    {
        private Trapezoid[] table;
        private bool[] deleted;
        public int Capacity { get; }

        public HashTable(int capacity)
        {
            Capacity = capacity;
            table = new Trapezoid[Capacity];
            deleted = new bool[Capacity];
        }

        // hash function based on perimeter
        private int Hash1(double perimeter)
        {
            int k = (int)Math.Round(perimeter);
            return Math.Abs(k) % Capacity;
        }

        // hash function for double hashing (must be non-zero and less than Capacity)
        private int Hash2(double perimeter)
        {
            int k = (int)Math.Round(perimeter);
            return 1 + (Math.Abs(k) % (Capacity - 1));
        }

        // task1
        public bool InsertLevel1(Trapezoid t)
        {
            int index = Hash1(t.GetPerimeter());

            if (table[index] == null || deleted[index])
            {
                table[index] = t;
                deleted[index] = false;
                return true;
            }
            return false;
        }

        // task 2
        public bool InsertLevel2(Trapezoid t)
        {
            double perimeter = t.GetPerimeter();
            int h1 = Hash1(perimeter);
            int h2 = Hash2(perimeter);

            for (int i = 0; i < Capacity; i++)
            {
                int index = (h1 + i * h2) % Capacity;

                if (table[index] == null || deleted[index])
                {
                    table[index] = t;
                    deleted[index] = false;
                    return true;
                }
            }
            return false; // full table
        }

        // task 3
        public void RemoveByArea(double maxArea)
        {
            int removedCount = 0;
            for (int i = 0; i < Capacity; i++)
            {
                if (table[i] != null && !deleted[i])
                {
                    if (table[i].GetArea() < maxArea)
                    {
                        deleted[i] = true;
                        removedCount++;
                    }
                }
            }
            Console.WriteLine($"\n[system] elements deleted: {removedCount} (area < {maxArea})");
        }

        // hashtable print method
        public void Print()
        {
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"{"index",-8} | {"state",-10} | {"data"}");
            Console.WriteLine(new string('-', 80));

            for (int i = 0; i < Capacity; i++)
            {
                if (table[i] == null)
                    Console.WriteLine($"{i,-8} | {"empty",-10} |");
                else if (deleted[i])
                    Console.WriteLine($"{i,-8} | {"deleted",-10} |");
                else
                    Console.WriteLine($"{i,-8} | {"busy",-10} | {table[i]}");
            }
            Console.WriteLine(new string('-', 80));
        }
    }

    // main program
    class Program
    {
        static void Main()
        {
            Random rnd = new Random();
            int tableSize = 11; // only prime numbers

            Console.WriteLine("task 1");
            HashTable ht1 = new HashTable(tableSize);
            for (int i = 0; i < 5; i++)
            {
                Trapezoid t = Trapezoid.GenerateRandom(rnd);
                bool success = ht1.InsertLevel1(t);
                Console.WriteLine(success ? $"succsesfuly added: P={t.GetPerimeter():F1}" : $"collision! can't be added P={t.GetPerimeter():F1}");
            }
            ht1.Print();


            Console.WriteLine("\ntask 2");
            HashTable ht2 = new HashTable(tableSize);
            for (int i = 0; i < 8; i++) 
            {
                Trapezoid t = Trapezoid.GenerateRandom(rnd);
                bool success = ht2.InsertLevel2(t);
                if (!success) Console.WriteLine("full table!");
            }
            ht2.Print();


            Console.WriteLine("\ntask 3");
            double maxAreaLimit = 30.0;
            Console.WriteLine($"removal criterion: area < {maxAreaLimit}");

            ht2.RemoveByArea(maxAreaLimit);
            ht2.Print();

            Console.ReadLine();
        }
    }
}