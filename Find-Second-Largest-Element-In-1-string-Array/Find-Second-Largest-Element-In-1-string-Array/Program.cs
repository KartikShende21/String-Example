using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_Second_Largest_Element_In_1_string_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ENter your string");
            string[]arr=Console.ReadLine().Split(' ');

            Console.WriteLine("Array Element");
            PrintArray(arr);

            Array.Sort(arr);

            string SecondLargest = arr[arr.Length - 2];
            Console.WriteLine($"Second Largest Elemnent (Lexicographically):{SecondLargest}");

        }

        static void PrintArray(string[]arr)
        {
            foreach (var item in arr)
                Console.Write(item + " ");
            Console.WriteLine();

        }
    }
}
