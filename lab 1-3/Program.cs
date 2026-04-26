using System;
using System.Collections.Generic;

namespace LabWork1_3
{

    public class Student
    {
        public uint StudentId { get; set; } 
        public string Surname { get; set; }
        public int Course { get; set; }
        public double AverageGrade { get; set; }
        public string Citizenship { get; set; }

        public Student(uint id, string surname, int course, double avgGrade, string citizenship)
        {
            StudentId = id;
            Surname = surname;
            Course = course;
            AverageGrade = avgGrade;
            Citizenship = citizenship;
        }

        public static void PrintTableHeader()
        {
            Console.WriteLine(new string('-', 75));
            Console.WriteLine($"| {"Студ. квиток",-12} | {"Прізвище",-15} | {"Курс",-5} | {"Середній бал",-12} | {"Громадянство",-15} |");
            Console.WriteLine(new string('-', 75));
        }

        public void PrintRow()
        {
            Console.WriteLine($"| {StudentId,-12} | {Surname,-15} | {Course,-5} | {AverageGrade,-12:F1} | {Citizenship,-15} |");
        }
    }


    public class TreeNode
    {
        public Student Data { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        public TreeNode(Student data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }


    public class BinaryTree
    {
        public TreeNode Root { get; private set; }

        public BinaryTree()
        {
            Root = null;
        }

        // add element
        public void Insert(Student data)
        {
            Root = InsertRec(Root, data);
        }

        private TreeNode InsertRec(TreeNode root, Student data)
        {
            if (root == null)
            {
                return new TreeNode(data);
            }

            if (data.StudentId < root.Data.StudentId)
                root.Left = InsertRec(root.Left, data);
            else if (data.StudentId > root.Data.StudentId)
                root.Right = InsertRec(root.Right, data);
            else
                Console.WriteLine($"[Помилка] Студент з ID {data.StudentId} вже існує!");

            return root;
        }

        //in order
        public void PrintInOrder()
        {
            Student.PrintTableHeader();
            PrintInOrderRec(Root);
            Console.WriteLine(new string('-', 75));
        }

        private void PrintInOrderRec(TreeNode root)
        {
            if (root != null)
            {
                PrintInOrderRec(root.Left);  
                root.Data.PrintRow();        
                PrintInOrderRec(root.Right);
            }
        }

        // search
        public List<Student> SearchByCriteria(int targetCourse, double minGrade, bool mustBeForeigner)
        {
            List<Student> results = new List<Student>();
            SearchRec(Root, targetCourse, minGrade, mustBeForeigner, results);
            return results;
        }

        private void SearchRec(TreeNode root, int course, double minGrade, bool mustBeForeigner, List<Student> results)
        {
            if (root != null)
            {
                SearchRec(root.Left, course, minGrade, mustBeForeigner, results);

                bool isForeigner = root.Data.Citizenship.ToLower() != "україна";
                if (root.Data.Course == course &&
                    root.Data.AverageGrade >= minGrade &&
                    (!mustBeForeigner || isForeigner))
                {
                    results.Add(root.Data);
                }

                SearchRec(root.Right, course, minGrade, mustBeForeigner, results);
            }
        }

        //delete element
        public void Delete(uint studentId)
        {
            Root = DeleteRec(Root, studentId);
        }

        private TreeNode DeleteRec(TreeNode root, uint studentId)
        {
            if (root == null) return root;

            
            if (studentId < root.Data.StudentId)
                root.Left = DeleteRec(root.Left, studentId);
            else if (studentId > root.Data.StudentId)
                root.Right = DeleteRec(root.Right, studentId);
            else
            {
                if (root.Left == null) return root.Right;
                else if (root.Right == null) return root.Left;

                root.Data = MinValue(root.Right);

                root.Right = DeleteRec(root.Right, root.Data.StudentId);
            }
            return root;
        }

        private Student MinValue(TreeNode root)
        {
            Student minv = root.Data;
            while (root.Left != null)
            {
                minv = root.Left.Data;
                root = root.Left;
            }
            return minv;
        }
    }


    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            BinaryTree tree = new BinaryTree();



            tree.Insert(new Student(500, "Іваненко", 3, 4.0, "Україна"));
            tree.Insert(new Student(300, "Сміт", 1, 4.8, "США"));
            tree.Insert(new Student(700, "Петренко", 2, 3.5, "Україна"));
            tree.Insert(new Student(200, "Джонсон", 1, 5.0, "Британія"));
            tree.Insert(new Student(400, "Мюллер", 1, 4.9, "Німеччина"));
            tree.Insert(new Student(100, "Коваленко", 1, 4.5, "Україна")); 

            Console.WriteLine("task 1");
            tree.PrintInOrder();

            Console.WriteLine("\ntask 2");
            Console.Write("Введіть курс: ");
            int searchCourse = int.Parse(Console.ReadLine());

            Console.Write("Введіть мінімальний середній бал (напр. 4,5): ");
            double searchGrade = double.Parse(Console.ReadLine());

            Console.Write("Шукати тільки іноземців? (т/н): ");
            bool isForeigner = Console.ReadLine().ToLower() == "т";

            List<Student> foundStudents = tree.SearchByCriteria(searchCourse, searchGrade, isForeigner);

            Console.WriteLine("\nРезультати пошуку:");
            if (foundStudents.Count > 0)
            {
                Student.PrintTableHeader();
                foreach (var s in foundStudents) s.PrintRow();
                Console.WriteLine(new string('-', 75));
            }
            else
            {
                Console.WriteLine("Вузлів, що задовольняють критеріям, не знайдено.");
            }

            Console.WriteLine("\ntask 3");
            if (foundStudents.Count > 0)
            {
                foreach (var s in foundStudents)
                {
                    Console.WriteLine($"Видалення студента з ID: {s.StudentId} ({s.Surname})...");
                    tree.Delete(s.StudentId);
                }

                Console.WriteLine("\nДерево після видалення (Послідовний обхід):");
                tree.PrintInOrder();
            }
            else
            {
                Console.WriteLine("Немає кого видаляти.");
            }

            Console.ReadLine();
        }
    }
}