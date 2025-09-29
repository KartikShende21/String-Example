using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validation_of_string_for_check_only_leterss
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enyer your string");
            string input = Console.ReadLine();
             
            if(input.All(char.IsLetter))
            {
                Console.WriteLine("Valid string only contain letters=" + input);
            }
            else
            {
                Console.WriteLine("Invalid string containg non letters char ="+input);
            }
        }
    }
}
