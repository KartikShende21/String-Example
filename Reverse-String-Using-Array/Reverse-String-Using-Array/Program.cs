using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_String_Using_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Enter your String");
            String Input=Console.ReadLine();

            char[] Chararray = Input.ToCharArray();
            char chartemp;
            int R;
            for (int i = 0; i<Chararray.Length/2;i++)
            {
                R = Chararray.Length - 1 - i;
                chartemp= Chararray[i];
                Chararray[i] = Chararray[R];
                Chararray[R] = chartemp;
            }
            string Reverse=new string (Chararray);

            Console.WriteLine("Reverse String is ="+Reverse);
        }
    }
}
