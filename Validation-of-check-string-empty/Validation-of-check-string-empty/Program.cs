using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validation_of_check_string_empty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("String cannot be empty");

            }
            else
            {
                Console.WriteLine("String is valid="+input);
            }
        }
    }
}
