using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_second_element_in_sentence_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input=Console.ReadLine();

            string[] words=input.Split(' ');
            if(words.Length>=2)
            {
                words[1] = ReverseRecursion(words[1]);

            }
            string result=string.Join(" ", words);

            Console.WriteLine("Revesrse second element in sentence  using recursion" + result);
        }

        //Recursion function
        static string ReverseRecursion(string str)
        {
            if(str.Length<=1)
                return str;

            return ReverseRecursion(str.Substring(1)) + str[0];
        }
    }
}
