using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validation_for_string_check_Digit_only
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your digits only");
            string input=Console.ReadLine();

            if(input.All(char.IsDigit) ) 
                {
                    Console.WriteLine("Valid : only digits=" + input);
                }
            else
            {
                Console.WriteLine("Invalid string with char ="+input);
            }
        }
    }
}
