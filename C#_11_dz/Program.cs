using System;

namespace C__11_dz
{

    public delegate bool TestItem(int y);

    internal class Program
    {

        public static void PrintArrayIf(int[] arr, TestItem Test)
        {
            foreach (int i in arr)
            {
                if(Test(i)) Console.Write($"{i} ");
            }
        }

        static void Main(string[] args)
        {
            int[] arr = { 2, 3, 4, 5, 8, 13, 17, 21, 24, 34, 40, 55, 61, 70, 83, 89, 90, 97, 100 };

            TestItem even = n => n % 2 == 0;
            PrintArrayIf(arr, even);
            Console.WriteLine();

            TestItem odd = n => n % 2 != 0;
            PrintArrayIf(arr, odd);
            Console.WriteLine();

            TestItem prime = n => {
                if (n <= 1) return false;
                for (int i = 2; i * i <= n; i++)
                {
                    if (n % i == 0) return false;
                }
                return true;
            };

            PrintArrayIf(arr, prime);
            Console.WriteLine();

            TestItem fib = n => {
                int a = 1, b = 1, c = 0;
                while(c < n)
                {
                    c = a + b;
                    a = b;
                    b = c;
                }
                return c == n;
            };
            PrintArrayIf(arr, fib);
            Console.WriteLine();

            Action hour = () => { Console.WriteLine(DateTime.Now.ToShortTimeString()); };
            hour();

            Action date = () => { Console.WriteLine(DateTime.Now.ToShortDateString()); };
            date();

            Action day = () => { Console.WriteLine(DateTime.Now.Day); };
            day();

            Func<double, double, double, double> areaTriangle = (a, b, c) => {
                double p = (a + b + c) / 2;
                return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            };
            Console.WriteLine(areaTriangle(3, 4, 5));

            Func<double, double, double> areaRectangle = (a, b) => a * b;
            Console.WriteLine(areaRectangle(5, 10));
        }
    }
}
