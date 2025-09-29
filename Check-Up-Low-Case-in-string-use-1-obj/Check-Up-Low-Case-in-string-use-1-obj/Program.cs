using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_Up_Low_Case_in_string_use_1_obj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            foreach(char ch in input)
            {
                if(ch>='A' && ch<='Z')
                {
                    Console.WriteLine("Upper case char=" + ch);
                }
            }
            foreach(char ch in input)
            {
                if(ch>='a' && ch<='z')
                {
                    Console.WriteLine("Lower case char=" + ch);
                }
            }
        }
    }
}
