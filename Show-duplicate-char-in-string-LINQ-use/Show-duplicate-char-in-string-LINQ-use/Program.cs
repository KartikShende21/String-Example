using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Show_duplicate_char_in_string_LINQ_use
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
             string input=Console.ReadLine();

            var duplicate = input.Where(c => input.Count(x => x == c) > 1).Distinct();

            Console.WriteLine("Duplicate char="+ string.Join(",", duplicate));
        }
    }
}
