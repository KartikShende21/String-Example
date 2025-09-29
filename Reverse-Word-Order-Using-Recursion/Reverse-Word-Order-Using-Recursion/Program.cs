using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_Word_Order_Using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ENter your Sentene");
            string input = Console.ReadLine();

            string[] Words = input.Split(' ');

            string rev = ReverseWords(Words, 0);
            Console.WriteLine("Reverse Word Order Is ="+ rev);
        }

        static string ReverseWords (string[] Words, int index)
        {
            if(index == Words.Length-1)
                return Words[index];

            return ReverseWords(Words, index+1) + " " + Words[index];
        }
    }
}
