using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Dup_Freom_String_Show_Unique
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input =Console.ReadLine();
            string result = "";
            foreach( char c in input)
            {
                bool alraeadyExists = false;

                foreach( char r in result)
                {
                    if (c == r)
                    {
                        alraeadyExists = true;
                        break;
                    }                      
                }
                if (!alraeadyExists)
                {
                    result += c;
                }
            }
            Console.WriteLine("Without inbuild function use ="+ result);
        }
    }
}
