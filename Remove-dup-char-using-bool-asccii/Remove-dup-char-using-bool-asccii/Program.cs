using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_dup_char_using_bool_asccii
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input = Console.ReadLine();

            bool[] seen = new bool[256];
            string result = "";
            foreach(char c in input)
            {
                if (!seen[c])
                {
                    seen[c] = true;
                    result += c;
                }
            }
            Console.WriteLine("Without dup=" + result);
        }
    }
}
