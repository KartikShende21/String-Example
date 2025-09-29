using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_duplicate_char_using_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sntence");
            string input=Console.ReadLine();

            Dictionary<char,int> freq=new Dictionary<char,int>();

            foreach(char c in input)
            {
                if(c !=' ')
                {
                    if(freq.ContainsKey(c))
                    {
                        freq[c]++;
                    }
                    else
                    {
                        freq[c] = 1;
                    }
                }
            }
            Console.WriteLine("Duplicate with count in dictionary");
            foreach (var kv in freq)
            {
                Console.WriteLine($"{kv.Key}:{kv.Value}");
            }
        }
    }
}
