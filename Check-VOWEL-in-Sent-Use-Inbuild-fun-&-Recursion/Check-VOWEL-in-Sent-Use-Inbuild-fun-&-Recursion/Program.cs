using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_VOWEL_in_Sent_Use_Inbuild_fun___Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Sentence");
            string input=Console.ReadLine();
            int VOWELCount = 0;
            foreach(char c in input.ToLower())
            {
                if(IsVowel(c))
                {
                    VOWELCount++;
                }

            }
            Console.WriteLine("Vowel Count is="+VOWELCount);
        }
        static bool IsVowel(char ch)
        {
            return "aeiou".Contains(ch);
        }
    }
}
