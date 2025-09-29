using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_dup_in_sentence_without_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input=Console.ReadLine();

            string checkchar = "";
            Console.WriteLine("Duplicate with count without using array=");

            foreach (char c in input)
            {
                if (checkchar.IndexOf(c) == -1)
                {
                    int count = 0;
                    foreach (char ch in input)
                    {
                        if (ch == c)
                            count++;
                    }
                    if (count > 1)
                    {
                        Console.WriteLine($"{c}={count}");
                    }

                    checkchar += c;
                }
            }
        }
    }
}
