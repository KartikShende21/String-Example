using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revesre_Sentence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter YOur Sentence");
            string Input=Console.ReadLine();

            char[ ] chars=Input.ToCharArray();

            Array.Reverse(chars);

            string rev =new string(chars);

            Console.WriteLine("Reverse Sentence Is ="+rev);
        }
    }
}
