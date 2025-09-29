using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_largest_element_in_string_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Array string");
            string[] arr = Console.ReadLine().Split(' ');

            Console.WriteLine("Array Element");
            PrintArray(arr);

            string Largest = arr[0];

            foreach(string s in arr)
            {
                if(s.Length>Largest.Length)

                {
                    Largest= s;
                }
            }
            Console.WriteLine($"Largest String (by length : {Largest}({Largest.Length} char");
                 
        }
        static void PrintArray(string[]arr)
        {
            foreach (var item in arr)
                Console.WriteLine(item + " ");
            Console.WriteLine();
        }
    }
}
