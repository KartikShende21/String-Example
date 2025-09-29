using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_String_Using_Simple_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String Name, Reverse = "";
            Console.WriteLine("Enter String");
            Name=Console.ReadLine();    

            for(int i=Name.Length-1; i>=0; i--)
            {
                Reverse=Reverse+Name[i];
            }
            Console.WriteLine("Reverse String = "+Reverse);
        }
    }
}
