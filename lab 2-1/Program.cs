using System;

namespace LabWork2_1
{
    class Program
    {
        // func task 1
        static double F1(double x)
        {
            return Math.Sin(x) / Math.Sqrt(x * x + 1);
        }

        // find roots task 2
        static double F2(double x)
        {
            return Math.Pow(x, 3) - 2 * Math.Pow(x, 2) - 6 * x - 1;
        }

        // method task 2
        static double dF2(double x)
        {
            return 3 * Math.Pow(x, 2) - 4 * x - 6;
        }

        // differential equation task 3
        static double F3(double x, double y)
        {
            return 2 * x - y;
        }

        // main
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine(" task 1");
            RunIntegration();

            Console.WriteLine("\n task 2 ");
            RunRoots();

            Console.WriteLine("\n task 3 ");
            RunDifferentialEquation();

            Console.ReadLine();
        }
        
        // methods
        static void RunIntegration()
        {
            Console.Write("Введіть початок інтервалу a (за замовчуванням 3): ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введіть кінець інтервалу b (за замовчуванням 8): ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введіть крок h (за замовчуванням 1,0): ");
            double h = double.Parse(Console.ReadLine());

            int n = (int)Math.Ceiling((b - a) / h);

            // square method 
            double sumRect = 0;
            for (int i = 0; i < n; i++)
            {
                double xMid = a + i * h + h / 2.0;
                sumRect += F1(xMid);
            }
            double rectResult = h * sumRect;

            // trapezoidal method
            double sumTrap = 0;
            for (int i = 1; i < n; i++)
            {
                sumTrap += F1(a + i * h);
            }
            double trapResult = h * ((F1(a) + F1(b)) / 2.0 + sumTrap);

            // simpson's method
            if (n % 2 != 0) n++; 
            double hSimp = (b - a) / n;
            double sumOdd = 0, sumEven = 0;
            for (int i = 1; i < n; i += 2) sumOdd += F1(a + i * hSimp);
            for (int i = 2; i < n; i += 2) sumEven += F1(a + i * hSimp);
            double simpResult = (hSimp / 3.0) * (F1(a) + F1(b) + 4 * sumOdd + 2 * sumEven);

            Console.WriteLine($"\nРезультати інтегрування:");
            Console.WriteLine($"- Метод прямокутників: {rectResult:F6}");
            Console.WriteLine($"- Метод трапецій:      {trapResult:F6}");
            Console.WriteLine($"- Метод Сімпсона:      {simpResult:F6}");
        }

        static void RunRoots()
        {
            Console.Write("Введіть початок інтервалу a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введіть кінець інтервалу b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введіть точність eps (наприклад 0,001): ");
            double eps = double.Parse(Console.ReadLine());

            if (F2(a) * F2(b) > 0)
            {
                Console.WriteLine("Помилка: На кінцях інтервалу функція має однаковий знак (можливо, коренів немає або їх парна кількість).");
                return;
            }

            Console.WriteLine($"\nШукаємо корінь на відрізку [{a}, {b}] з точністю {eps}");

            // dichotomy method
            double left = a, right = b, c = 0;
            int iterBisect = 0;
            while (Math.Abs(right - left) > eps)
            {
                c = (left + right) / 2.0;
                if (F2(left) * F2(c) <= 0) right = c;
                else left = c;
                iterBisect++;
            }
            Console.WriteLine($"- Метод дихотомії: x = {c:F5} (Ітерацій: {iterBisect})");

            // newton method
            double xN = b;
            int iterNewton = 0;
            while (Math.Abs(F2(xN)) > eps)
            {
                xN = xN - F2(xN) / dF2(xN);
                iterNewton++;
                if (iterNewton > 1000) break;
            }
            Console.WriteLine($"- Метод Ньютона:   x = {xN:F5} (Ітерацій: {iterNewton})");

            // hord method
            double xC0 = a, xC1 = b, xC_next = 0;
            int iterChord = 0;
            while (Math.Abs(xC1 - xC0) > eps)
            {
                xC_next = xC1 - F2(xC1) * (xC1 - xC0) / (F2(xC1) - F2(xC0));
                xC0 = xC1;
                xC1 = xC_next;
                iterChord++;
            }
            Console.WriteLine($"- Метод хорд:      x = {xC1:F5} (Ітерацій: {iterChord})");
        }

        // euler method for differential equations
        static void RunDifferentialEquation()
        {
            Console.Write("Введіть початкове значення x0: ");
            double x0 = double.Parse(Console.ReadLine());

            Console.Write("Введіть початкове значення y0: ");
            double y0 = double.Parse(Console.ReadLine());

            Console.Write("Введіть кінцеве значення xn: ");
            double xn = double.Parse(Console.ReadLine());

            Console.Write("Введіть крок h: ");
            double h = double.Parse(Console.ReadLine());

            Console.WriteLine("\nРозв'язок методом Ейлера:");
            Console.WriteLine(new string('-', 25));
            Console.WriteLine($"| {"x",-10} | {"y",-10} |");
            Console.WriteLine(new string('-', 25));

            double x = x0;
            double y = y0;

            while (x <= xn + h / 2.0)
            {
                Console.WriteLine($"| {x,-10:F4} | {y,-10:F4} |");
                y = y + h * F3(x, y);
                x = x + h;
            }
            Console.WriteLine(new string('-', 25));
        }
    }
}