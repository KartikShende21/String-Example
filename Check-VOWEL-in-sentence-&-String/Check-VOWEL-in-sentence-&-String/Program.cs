using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_VOWEL_in_sentence___String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Sentence");
            string input=Console.ReadLine();

            for(int i=0;i<input.Length; i++)
            {
                char c=char.ToLower(input[i]);
                if(c=='a' || c=='e' || c=='i' || c=='o' || c=='u')
                {
                    Console.Write(c + " ");
                }
            }
        }
    }
}
