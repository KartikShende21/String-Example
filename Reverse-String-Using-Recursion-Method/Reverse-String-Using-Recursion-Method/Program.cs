using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_String_Using_Recursion_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your String");
            String Input = Console.ReadLine();
            String Reverse = ReverseString(Input);
            Console.WriteLine("Reverse STring Using Recursion =" + Reverse);
        }

        //Recursion FUnction
        static string ReverseString (String str)
        {
            if(str.Length<=1)
                return str;

            return str[str.Length-1] + ReverseString(str.Substring(0,str.Length-1));
        }
    }
}
