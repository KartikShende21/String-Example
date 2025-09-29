using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Validation_check_string_is_Alphanumeric
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input = Console.ReadLine();

            if(Regex.IsMatch(input,"^[A-Za-z0-9]+$"))
            {
                Console.WriteLine("Valid:Alphanumeric char=" + input);

            }
            else
            {
                Console.WriteLine("Invalid string contain spacial char =" + input);
            }
        }
    }
}
