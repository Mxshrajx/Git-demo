using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class pgm2
    {
        public static void PrintArgs(string[] args)
        {
            Console.WriteLine(args.Length > 0 ? args[0] : "no args");
        }
    }
}
