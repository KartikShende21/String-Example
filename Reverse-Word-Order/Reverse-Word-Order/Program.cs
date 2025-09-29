using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_Word_Order
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Sentence");
            string input = Console.ReadLine();

            String[ ] Words= input.Split(' ');
            Array.Reverse(Words);

            string rev= string.Join(" ", Words);

            Console.WriteLine("Reverse Word in sentence =" + rev);
        }
    }
}
