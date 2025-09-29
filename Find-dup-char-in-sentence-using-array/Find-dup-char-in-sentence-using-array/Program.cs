using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Find_dup_char_in_sentence_using_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input =Console.ReadLine();

            int[] freq = new int[256];

            foreach(char c in input)
            {
                if(c != ' ')
                {
                    freq[c]++;
                }
            }
            Console.WriteLine("Duplicate with count array :");

            for (int i = 0; i < freq.Length; i++)
            {
                if (freq[i] > 1)
                {
                    Console.WriteLine($"{(char)i}={freq[i]}");
                }
            }
        }
    }
}
