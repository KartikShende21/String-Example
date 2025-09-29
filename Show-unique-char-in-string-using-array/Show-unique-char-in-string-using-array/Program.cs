using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Show_unique_char_in_string_using_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            int[] freq = new int[256];
            string result = "";
            foreach(char c in input)
            {
                if (freq[c] ==0)
                {
                    result += c;
                    freq[c] = 1;
                }
            }
            Console.WriteLine("Without Duplicate char="+result);
        }
    }
}
