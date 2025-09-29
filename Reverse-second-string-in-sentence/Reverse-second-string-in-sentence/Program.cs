using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_second_string_in_sentence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Sentence");
            string input=Console.ReadLine();

            string[] word=input.Split(' ');

            if(word.Length>=2)
            {
                char[] chars = word[1].ToCharArray();
                Array.Reverse(chars);
                word[1]= new string(chars);
            }
            string result=string.Join(" ", word);

            Console.WriteLine("Output of second word revese="+result);
        }
    }
}
