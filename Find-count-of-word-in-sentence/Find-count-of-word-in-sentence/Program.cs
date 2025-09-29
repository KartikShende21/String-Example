using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_count_of_word_in_sentence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input=Console.ReadLine();

            string[] words = input.Split(new char[] { ' ' } , StringSplitOptions.RemoveEmptyEntries);


            Console.WriteLine("total word count in sentence=" + words.Length);

        }
    }
}
