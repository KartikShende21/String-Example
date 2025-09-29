using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_Sentence_Without_Inbuild_Function
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string:");
            string input = Console.ReadLine();

            string word = "";
            string[] words = new string[100];  // to store words
            int count = 0;

            // Break input into words manually
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] != ' ')
                {
                    word += input[i];
                }
                else
                {
                    words[count] = word;
                    count++;
                    word = "";
                }
            }

            // store last word
            words[count] = word;
            count++;

            // Print in reverse order
            for (int i = count - 1; i >= 0; i--)
            {
                Console.Write(words[i] + " ");
            }
        
        }
    }
}
