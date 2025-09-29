using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_up_low_char_in_string_using_2_obj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            string Upper = " ";
            string lower = " ";

            foreach(char ch in input)
            {
                if(ch>='A' && ch<='Z')
                {
                    Upper += ch;
                }
            }
            foreach(char ch in input)
            {
                if(ch >='a' && ch<='z')
                {
                    lower += ch;
                }
            }
            Console.WriteLine("Upper case char=" + Upper);
            Console.WriteLine("Lower Case char="+lower);
        }
    }
}
