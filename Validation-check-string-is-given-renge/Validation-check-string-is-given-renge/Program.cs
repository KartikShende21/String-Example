using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validation_check_string_is_given_renge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int maxlength = 10;
            int minlength = 3;

            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            if (input.Length >= minlength && input.Length <= maxlength)
            {
                Console.WriteLine($"Valid string length:{input.Length} Char");
            }
            else
            {
                Console.WriteLine($"Invalid string length should be between" +
                                          $" {minlength} and {maxlength}");
            }
        }
    }
}
