using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rev_2_word_use_2_array_merg_then_rev_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first sentence");
            string sentence1=Console.ReadLine();

            Console.WriteLine("Enter your second sentence");
            string sentence2=Console.ReadLine();

            string merged=sentence1 + " " + sentence2;
            int firstspace = merged.IndexOf(' ');
            int secondspace = merged.IndexOf(' ', firstspace + 1);

            if (firstspace == -1)
            {
                Console.WriteLine("Merged sentenence does not have second sentence");
                return;
            }

            if (secondspace == -1)
                secondspace += merged.Length;
            string firstword=merged.Substring(0, firstspace);
            string secondword = merged.Substring(firstspace + 1, secondspace - firstspace - 1);
            string remeaning = merged.Substring(secondspace);
            string reversedsecond=reversedword(secondword);
            string result = firstword + " " + reversedsecond + " " + remeaning;
            Console.WriteLine("Merged sentence=" + merged);
            Console.WriteLine("Result of second word reversed=" + result);
        }
        //recursion function
        static string reversedword(string word)
        {
            if(word.Length<=1) return word;
            return word[word.Length-1]+reversedword(word.Substring(0, word.Length-1));
        }
    }
}
