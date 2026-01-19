using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testeurProjet
{
    internal class Program
    {
     /*   static int Factorial(int n)
        {
            int result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }*/
        static void Main(string[] args)
        {
            int n = 6;
            int f = Factorial(n);
            Console.WriteLine($"Factorial({n})={f}");
            Console.ReadKey();
        }
        static int Factorial(int n)
        {
            if (n <= 0)
            {
                return 1;
            }
            return n * Factorial(n - 1);
        }
    }
}
