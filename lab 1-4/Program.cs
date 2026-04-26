using System;

namespace LabWork1_4
{

    public class Student
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public string Gender { get; set; }

        public Student(string surname, string name, string group, string gender)
        {
            Surname = surname;
            Name = name;
            Group = group;
            Gender = gender;
        }

        public override string ToString()
        {
            return $"Ім'я: {Name,-10} | Прізвище: {Surname,-12} | Група: {Group,-5} | Стать: {Gender}";
        }
    }



    //task2
    public class SinglyLinkedList
    {
        public class Node
        {
            public Student Data;
            public Node Next;
            public Node(Student data) { Data = data; }
        }

        public Node Head;

        public void Add(Student data)
        {
            if (Head == null) Head = new Node(data);
            else
            {
                Node current = Head;
                while (current.Next != null) current = current.Next;
                current.Next = new Node(data);
            }
        }

        public void Print()
        {
            Node current = Head;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            }
        }

        public void SelectionSortByName()
        {
            Node current = Head;
            while (current != null)
            {
                Node minNode = current;
                Node temp = current.Next;

                while (temp != null)
                {
                    if (string.Compare(temp.Data.Name, minNode.Data.Name, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        minNode = temp;
                    }
                    temp = temp.Next;
                }

                if (minNode != current)
                {
                    Student tempData = current.Data;
                    current.Data = minNode.Data;
                    minNode.Data = tempData;
                }
                current = current.Next;
            }
        }
    }

    //task 1 and 3
    public class ArraySorter
    {
        //task 1
        public static void SelectionSort(Student[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (string.Compare(arr[j].Name, arr[minIdx].Name, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        minIdx = j;
                    }
                }
                Student temp = arr[minIdx];
                arr[minIdx] = arr[i];
                arr[i] = temp;
            }
        }

        //task 3
        public static void DualPivotQuicksort(Student[] arr, int low, int high)
        {
            if (low < high)
            {
                int lp, rp; 
                Partition(arr, low, high, out lp, out rp);

                DualPivotQuicksort(arr, low, lp - 1);
                DualPivotQuicksort(arr, lp + 1, rp - 1);
                DualPivotQuicksort(arr, rp + 1, high);
            }
        }

        private static void Partition(Student[] arr, int low, int high, out int lp, out int rp)
        {
            if (string.Compare(arr[low].Name, arr[high].Name, StringComparison.OrdinalIgnoreCase) > 0)
                Swap(arr, low, high);

            Student p1 = arr[low];
            Student p2 = arr[high];

            int j = low + 1;
            int g = high - 1;
            int k = low + 1;

            while (k <= g)
            {
                if (string.Compare(arr[k].Name, p1.Name, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    Swap(arr, k, j);
                    j++;
                }
                else if (string.Compare(arr[k].Name, p2.Name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    while (string.Compare(arr[g].Name, p2.Name, StringComparison.OrdinalIgnoreCase) > 0 && k < g)
                        g--;

                    Swap(arr, k, g);
                    g--;

                    if (string.Compare(arr[k].Name, p1.Name, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        Swap(arr, k, j);
                        j++;
                    }
                }
                k++;
            }

            j--;
            g++;
            Swap(arr, low, j);
            Swap(arr, high, g);

            lp = j;
            rp = g;
        }

        private static void Swap(Student[] arr, int i, int j)
        {
            Student temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        public static void PrintArray(Student[] arr)
        {
            foreach (var student in arr)
                Console.WriteLine(student);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Student[] initialStudents = new Student[]
            {
                new Student("Коваленко", "Олег", "КН-21", "Чол"),
                new Student("Бойко", "Анна", "КН-21", "Жін"),
                new Student("Мельник", "Ярослав", "КН-22", "Чол"),
                new Student("Шевченко", "Марія", "КН-22", "Жін"),
                new Student("Іваненко", "Віктор", "КН-21", "Чол"),
                new Student("Ткачук", "Богдан", "КН-22", "Чол")
            };

            Console.WriteLine("task1");
            Student[] arr1 = (Student[])initialStudents.Clone();
            Console.WriteLine("До сортування:");
            ArraySorter.PrintArray(arr1);

            ArraySorter.SelectionSort(arr1);

            Console.WriteLine("\nПісля сортування (за ім'ям):");
            ArraySorter.PrintArray(arr1);


            Console.WriteLine("\n\ntask 2");
            SinglyLinkedList list = new SinglyLinkedList();
            foreach (var s in initialStudents) list.Add(new Student(s.Surname, s.Name, s.Group, s.Gender));

            Console.WriteLine("До сортування:");
            list.Print();

            list.SelectionSortByName();

            Console.WriteLine("\nПісля сортування (за ім'ям):");
            list.Print();


            Console.WriteLine("\n\ntask 3");
            Student[] arr3 = (Student[])initialStudents.Clone();
            Console.WriteLine("До сортування:");
            ArraySorter.PrintArray(arr3);

            ArraySorter.DualPivotQuicksort(arr3, 0, arr3.Length - 1);

            Console.WriteLine("\nПісля сортування (за ім'ям):");
            ArraySorter.PrintArray(arr3);

            Console.ReadLine();
        }
    }
}