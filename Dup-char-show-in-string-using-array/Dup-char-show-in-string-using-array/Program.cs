using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dup_char_show_in_string_using_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();
            int[] freq = new int[256];

            char[] chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                freq[chars[i]]++;

            }
            Console.Write("Duplicate char=");
            for (int i = 0; i < freq.Length; i++)
            {
                if (freq[i] > 1)
                {
                    Console.Write((char)i+" ");
                }
            }
        }
    }
}
