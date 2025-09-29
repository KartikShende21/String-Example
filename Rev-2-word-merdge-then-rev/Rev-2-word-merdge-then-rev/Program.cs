using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rev_2_word_merdge_then_rev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first sentence");
            string sentence1=Console.ReadLine();

            Console.WriteLine("Enter your second sentence");
            string sentence2=Console.ReadLine();

            string merged=sentence1+sentence2;
            int firstspace = merged.IndexOf(' ');
            int secondspace = merged.IndexOf(' ', firstspace + 1);
            if(firstspace==-1)
            {
                Console.WriteLine("Merged sentence does not have second string");
            }
            if(secondspace==-1)
            {
                secondspace = merged.Length;

            }
            string firstword=merged.Substring(0,firstspace);
            string secondword = merged.Substring(firstspace + 1, secondspace - firstspace - 1);
            string remaining = merged.Substring(secondspace);
            string reversedsecond = " ";
            for ( int i=secondword.Length-1; i>=0;i--)
            {
                reversedsecond += secondword[i];
            }
            string result = firstword + " " + reversedsecond + " "+ remaining;

            Console.WriteLine("Merged Sentence:" + merged);
            Console.WriteLine("Result of second word revesed=" + result);
        }
    }
}
