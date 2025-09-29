using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Show_Non_TRepeted_char_in_string_using_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            int[] freq=new int[256];

            foreach(char c in input)
            {
                freq[c]++;

            }
            Console.Write("Non repeted char=");
            foreach(char c in input)
            {
                if (freq[c]==1)
                {
                    Console.Write(c);
                }
            }

        }
    }
}
