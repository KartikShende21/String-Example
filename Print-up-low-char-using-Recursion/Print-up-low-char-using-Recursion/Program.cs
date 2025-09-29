using System;

namespace Print_up_low_char_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input = Console.ReadLine();

            Console.WriteLine("Upper case = " + Upper(input, 0));
            Console.WriteLine("Lower case = " + Lower(input, 0));
        }

        // recursion function for uppercase letters
        static string Upper(string str, int index)
        {
            if (index >= str.Length)
                return "";

            if (char.IsUpper(str[index]))
                return str[index] + Upper(str, index + 1);
            else
                return Upper(str, index + 1);
        }

        // recursion function for lowercase letters
        static string Lower(string str, int index)
        {
            if (index >= str.Length)
                return "";

            if (char.IsLower(str[index]))
                return str[index] + Lower(str, index + 1);
            else
                return Lower(str, index + 1);
        }
    }
}
