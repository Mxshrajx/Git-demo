using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class pgm3
    {
        public static void datatypes()
        {
            int a = 42;
            long big = 3_000_000_000L;
            float f = 3.14f;
            double d = 2.71828;
            decimal money = 19.99m;
            bool ok = true;
            char letter = 'A';
            Console.WriteLine($"int: {a}");
            Console.WriteLine($"long: {big}");
            Console.WriteLine($"float: {f}");
            Console.WriteLine($"double: {d}");
            Console.WriteLine($"decimal: {money}");
            Console.WriteLine($"bool: {ok}");
            Console.WriteLine($"char: {letter}");

        }
    }
}
