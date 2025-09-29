using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_Second_Element_In_Sentence_Without_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input=Console.ReadLine();

            int firstspace=input.IndexOf(' ');
            int secondspace=input.IndexOf(' ',firstspace+1);

            if(secondspace==-1)
                secondspace=input.Length;
            string firstword=input.Substring(0,firstspace);
            string secondword = input.Substring(firstspace + 1, secondspace - firstspace - 1);
            string reveredsecond = " ";
            for(int i=secondword.Length-1;i>=0;i--)
            {
                reveredsecond += secondword[i];
            }
            string remaining = input.Substring(secondspace);
            string result = firstword + " " + reveredsecond + remaining;
            Console.WriteLine("Final result"+result);
        }
    }
}
