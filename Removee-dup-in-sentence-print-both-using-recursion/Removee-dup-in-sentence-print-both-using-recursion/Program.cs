using System;

namespace Removee_dup_in_sentence_print_both_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Sentence:");
            string input = Console.ReadLine();

            Console.WriteLine("Input: " + input);
            Console.Write("Duplicate characters using recursion: ");
            FindDuplicate(input, 0);
            Console.WriteLine();

            string withoutDup = RemoveDuplicate(input, 0, "");
            Console.WriteLine("After removing duplicates: " + withoutDup);
        }

        // Recursion method to print duplicates
        static void FindDuplicate(string str, int index)
        {
            if (index >= str.Length)
                return;

            char current = str[index];
            int count = 0;

            for (int i = index + 1; i < str.Length; i++)
            {
                if (str[i] == current)
                    count++;
            }

            if (count > 0 && str.IndexOf(current) == index)
                Console.Write(current + " ");

            FindDuplicate(str, index + 1);
        }

        // Recursion method to remove duplicates
        static string RemoveDuplicate(string str, int index, string result)
        {
            if (index >= str.Length)
                return result;

            char current = str[index];

            if (result.IndexOf(current) == -1)
                result += current;

            return RemoveDuplicate(str, index + 1, result);
        }
    }
}
