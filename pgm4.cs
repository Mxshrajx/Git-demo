using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    internal class pgm4
    {
        public static void string1()
        {
            string s = "Hello Vishal";
            Console.WriteLine(s);
            string s1 = $"User: {Environment.UserName}, Date: {DateTime.Today:d}";
            Console.WriteLine(s1);
        }
        public static void stringBuild2() {
            var sb = new StringBuilder();
            sb.AppendLine("vishal");
            sb.AppendLine("Mishra");
            string s = sb.ToString();
            Console.WriteLine(s);

        }
    }
}
