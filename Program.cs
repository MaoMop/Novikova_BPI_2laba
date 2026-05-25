using System;

namespace Novikova_BPI_2laba
{
    public class IntegralSearch
    {
        public static double Integral(double a, double x, double m, int n)
        {
            double lnA = Math.Log(a);

            if (n == 1) {
                return (x * Math.Pow(a, m * x) / (m * lnA) - Math.Pow(a, m * x) / (m * Math.Pow(lnA, 2)));
            }
            else 
            {
                return (Math.Pow(x, n) * Math.Pow(a, m * x)) / (m * lnA) - (n / (m * lnA)) * Integral(a, x, m, n - 1);
            }
            
           
        }

        public static double DefineInteger(double xMin, double xMax, double a, double m, int n)
        {
            return Integral(a, xMax, m, n) - Integral(a, xMin, m, n);
        }

        class Program
        {
            static void Main()
            {
                Console.Write("Введите a: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Введите m: ");
                double m = double.Parse(Console.ReadLine());

                Console.Write("Введите n (целое неотрицательное): ");
                int n = int.Parse(Console.ReadLine());

                Console.Write("Введите нижний предел интегрирования x_min: ");
                double xMin = double.Parse(Console.ReadLine());

                Console.Write("Введите верхний предел интегрирования x_max: ");
                double xMax = double.Parse(Console.ReadLine());

                Console.WriteLine($"\nЗначение определённого интеграла: {DefineInteger(xMin, xMax,a,m,n):F4}");
            }
        }
    }
}
