using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Validation_of_string_using_nested_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your string");
            string input = Console.ReadLine();

            int minlength = 3;
            int maxlength = 10;

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Invalid string canont be empty");
            }
            else if (input.All(char.IsLetter))
            {
                Console.WriteLine("valid only letters");
            }
            else
            {
                if (input.All(char.IsDigit))
                {
                    Console.WriteLine("Valid:only Digits");
                }
                else
                {
                    if (Regex.IsMatch(input, "^[A-Za-z0-9]+$"))
                    {
                        Console.WriteLine("Valid:Aplhanumeric");
                    }
                    else
                    {
                        Console.WriteLine("Invalid string contain spacial charecter");
                    }
                }
            }
            if (input.Length >= minlength && input.Length <= maxlength)
            {
                Console.WriteLine($"valid length{input.Length}char");
            }
            else
            {
                Console.WriteLine($"Invalid length: lenght must br{minlength} to {maxlength} charecter");
            }
        }
    }
}
