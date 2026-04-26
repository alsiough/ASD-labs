using System;
using System.Collections.Generic;
using System.Linq;

namespace LabWork1_5
{

    public class Student
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public int Course { get; set; }
        public string Gender { get; set; }
        public bool InHostel { get; set; }

        public string Group { get; set; }

        public Student(string surname, string name, int course, string gender, bool inHostel, string group = "Unknown")
        {
            Surname = surname;
            Name = name;
            Course = course;
            Gender = gender;
            InHostel = inHostel;
            Group = group;
        }

        public override string ToString()
        {
            string hostelStr = InHostel ? "Так" : "Ні";
            return $"[{Group}] {Surname} {Name}, {Course} курс, {Gender}, Гурт: {hostelStr}";
        }
    }


    public class Level1_ArraySearch
    {
        public static int SequentialSearchForDeletion(Student[] arr, int currentSize)
        {
            for (int i = 0; i < currentSize; i++)
            {
                if (arr[i] != null &&
                    arr[i].Gender.ToLower() == "чол" &&
                    arr[i].Course == 6 &&
                    arr[i].InHostel)
                {
                    return i; 
                }
            }
            return -1;
        }

        public static void RunLevel1()
        {
            Console.WriteLine("task 1");

            Student[] students = new Student[20];
            students[0] = new Student("Іваненко", "Іван", 1, "Чол", true);
            students[1] = new Student("Петренко", "Петро", 6, "Чол", true); 
            students[2] = new Student("Коваленко", "Олена", 6, "Жін", true);
            students[3] = new Student("Сидоренко", "Олег", 6, "Чол", false);
            students[4] = new Student("Гриценко", "Максим", 6, "Чол", true); 
            students[5] = new Student("Бойко", "Анна", 2, "Жін", false);

            for (int i = 6; i < 20; i++)
                students[i] = new Student($"Студент{i}", $"Ім'я{i}", 3, "Жін", false);

            int currentSize = 20;

            Console.WriteLine("Масив до видалення (перші 10):");
            for (int i = 0; i < 10; i++) Console.WriteLine(students[i]);

            int indexToRemove;
            while ((indexToRemove = SequentialSearchForDeletion(students, currentSize)) != -1)
            {
                Console.WriteLine($"\nЗнайдено для видалення: {students[indexToRemove]}");

                for (int i = indexToRemove; i < currentSize - 1; i++)
                {
                    students[i] = students[i + 1];
                }
                students[currentSize - 1] = null;
                currentSize--;
            }

            Console.WriteLine("\nМасив після видалення:");
            for (int i = 0; i < currentSize; i++)
            {
                if (i < 6) Console.WriteLine(students[i]); 
            }
        }
    }

// task 2 and 3
    public class BSTNode
    {
        public Student Data;
        public BSTNode Left, Right;
        public int Height;

        public BSTNode(Student data)
        {
            Data = data;
            Height = 1;
        }
    }

    public class AVLTree
    {
        public BSTNode Root;
        private int Height(BSTNode node) => node == null ? 0 : node.Height;
        private int GetBalance(BSTNode node) => node == null ? 0 : Height(node.Left) - Height(node.Right);
        private BSTNode RotateRight(BSTNode y)
        {
            BSTNode x = y.Left;
            BSTNode T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;
            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;

            return x;
        }

        private BSTNode RotateLeft(BSTNode x)
        {
            BSTNode y = x.Right;
            BSTNode T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;
            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;

            return y;
        }

        public void Insert(Student data)
        {
            Root = InsertRec(Root, data);
        }

        private BSTNode InsertRec(BSTNode node, Student data)
        {

            if (node == null) return new BSTNode(data);

            int cmp = string.Compare(data.Group, node.Data.Group, StringComparison.OrdinalIgnoreCase);

            if (cmp < 0)
                node.Left = InsertRec(node.Left, data);
            else if (cmp > 0)
                node.Right = InsertRec(node.Right, data);
            else 
                return node;

            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));

            int balance = GetBalance(node);

            if (balance > 1 && string.Compare(data.Group, node.Left.Data.Group, StringComparison.OrdinalIgnoreCase) < 0)
                return RotateRight(node);

            if (balance < -1 && string.Compare(data.Group, node.Right.Data.Group, StringComparison.OrdinalIgnoreCase) > 0)
                return RotateLeft(node);

            if (balance > 1 && string.Compare(data.Group, node.Left.Data.Group, StringComparison.OrdinalIgnoreCase) > 0)
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }

            if (balance < -1 && string.Compare(data.Group, node.Right.Data.Group, StringComparison.OrdinalIgnoreCase) < 0)
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }

            return node;
        }

        public Student Search(string groupKey)
        {
            BSTNode result = SearchRec(Root, groupKey);
            return result?.Data;
        }

        private BSTNode SearchRec(BSTNode root, string key)
        {
            if (root == null) return null;

            int cmp = string.Compare(key, root.Data.Group, StringComparison.OrdinalIgnoreCase);

            if (cmp == 0) return root;
            if (cmp < 0) return SearchRec(root.Left, key);
            return SearchRec(root.Right, key);
        }

        public void PrintBFS()
        {
            if (Root == null) return;

            Queue<BSTNode> queue = new Queue<BSTNode>();
            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                BSTNode current = queue.Dequeue();
                Console.WriteLine(current.Data);

                if (current.Left != null) queue.Enqueue(current.Left);
                if (current.Right != null) queue.Enqueue(current.Right);
            }
        }
    }


    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Level1_ArraySearch.RunLevel1();

            Console.WriteLine("\n\ntask 2 and 3");
            AVLTree tree = new AVLTree();

            Console.WriteLine("Додавання елементів у дерево...");
            tree.Insert(new Student("СтудентА", "Ім'я", 2, "Чол", false, "КН-21"));
            tree.Insert(new Student("СтудентБ", "Ім'я", 2, "Жін", true, "КН-11"));
            tree.Insert(new Student("СтудентВ", "Ім'я", 3, "Чол", false, "КН-31"));
            tree.Insert(new Student("СтудентГ", "Ім'я", 1, "Жін", false, "КН-01"));

            Console.WriteLine("\nОбхід дерева у ширину (BFS):");
            tree.PrintBFS();

            string searchGroup = "КН-31";
            Console.WriteLine($"\nШукаємо студента з групи {searchGroup}...");
            Student found = tree.Search(searchGroup);

            if (found != null)
                Console.WriteLine($"Знайдено: {found}");
            else
                Console.WriteLine("Студента не знайдено.");

            Console.ReadLine();
        }
    }
}