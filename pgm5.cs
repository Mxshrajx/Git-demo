using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class pgm5
    {
        public static void vartype()
        {
            var x = 10;
            Console.WriteLine(x.GetType());
            var l = new List<int>();
            Console.WriteLine(l.GetType());
        }
    }
}
