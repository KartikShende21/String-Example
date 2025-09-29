using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_VOWEL_in_sentence_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input=Console.ReadLine();

            Console.WriteLine("VOWEL in sentence=" + ShowVOWEL(input, 0));

        }
        static string ShowVOWEL(string str, int index)
        {
            if(index>=str.Length)
            {
                return str;
            }
            char c = char.ToLower(str[index]);
            if(c=='a'||c=='e'||c=='i'||c=='o'||c=='u')
            {
                Console.WriteLine(" "+c);
            }
            return ShowVOWEL(str, index + 1);
        }
    }
}
