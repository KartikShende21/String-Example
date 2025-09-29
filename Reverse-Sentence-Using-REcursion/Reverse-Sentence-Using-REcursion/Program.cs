using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_Sentence_Using_REcursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input= Console.ReadLine();

            string Revesre = ReverseSentence(input);
            Console.WriteLine("Reverse sentence using recursion is=" + Revesre);
        }
         
        // Recursion Method
        static string ReverseSentence (string str)
        {
            if(str.Length<=1)
                return str;
            return str[str.Length-1] + ReverseSentence(str.Substring(0,str.Length-1));  
        }
    }
}
