using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printing_ASCII_value_using_Recursion_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your chrector");
            string input=Console.ReadLine();

            Console.WriteLine("\n ASCII value =");
            PrintAsciiRecuresion(input, 0);

        }
        //Recursion fnction
        static void PrintAsciiRecuresion(string str, int index)
        {
            if (index >= str.Length)
                return;

            char ch= str[index];
            Console.WriteLine($"Charectoris={ch} and ASCII value is={(int)ch}");
            PrintAsciiRecuresion(str, index + 1);
        }
    }
}
