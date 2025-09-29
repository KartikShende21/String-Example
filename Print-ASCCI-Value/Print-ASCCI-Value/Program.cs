using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_ASCCI_Value
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Charector");
            char ch = Console.ReadLine()[0];

            int ascii= (int)ch;

            Console.WriteLine($"ASCII VALUE OF{ch} Is={ascii} ");

        }
    }
}
