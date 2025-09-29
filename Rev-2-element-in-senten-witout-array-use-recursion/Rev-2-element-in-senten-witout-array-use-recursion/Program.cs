using System;

namespace Rev_2_element_in_sentence_without_array_use_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence:");
            string input = Console.ReadLine();

            int firstspace = input.IndexOf(' ');
            int secondspace = input.IndexOf(' ', firstspace + 1);

            if (secondspace == -1)
            {
                secondspace = input.Length; // if no 3rd word, take till end
            }

            string firstword = input.Substring(0, firstspace);
            string secondword = input.Substring(firstspace + 1, secondspace - firstspace - 1);
            string reversed = ReversedWord(secondword);
            string remaining = input.Substring(secondspace);

            string result = firstword + " " + reversed + remaining;
            Console.WriteLine("Final result = " + result);
        }

        // recursion function to reverse a string
        static string ReversedWord(string str)
        {
            if (str.Length <= 1) return str;

            return str[str.Length - 1] + ReversedWord(str.Substring(0, str.Length - 1));
        }
    }
}
