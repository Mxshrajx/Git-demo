using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class pgm6
    {
        public static void nullable()
        {
            int? n = null;
            Console.WriteLine(n ?? 5);
            int value = n ?? 0;
            Console.WriteLine(value);
        }
    }
}
