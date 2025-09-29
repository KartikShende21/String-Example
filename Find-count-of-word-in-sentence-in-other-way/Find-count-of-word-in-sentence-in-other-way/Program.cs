using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_count_of_word_in_sentence_in_other_way
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input= Console.ReadLine();

            int totalCharecter = input.Split(' ').Length;

            Console.WriteLine("Total count of word in sentence is=" + totalCharecter);
        }
    }
}
