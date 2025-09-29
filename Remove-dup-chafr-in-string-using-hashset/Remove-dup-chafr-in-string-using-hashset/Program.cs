using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_dup_chafr_in_string_using_hashset
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            HashSet<char> seen = new HashSet<char>();
            string result = "";
            foreach (char c in input)
            {
                if (seen.Add(c)) 
                    result += c;
            }
            Console.WriteLine("Without Dup char="+result);
        }
    }
}
