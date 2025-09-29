using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorting_of_two_string_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first array");
            string[] arr1=Console.ReadLine().Split(' ',(char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Enter your first array");
            string[] arr2 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Before sorting");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2",arr2);

            Array.Sort(arr1);
            Array.Sort(arr2);

            Console.WriteLine("After Sorting ");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);
   
            
        }
        static void PrintArray(string name,string[] arr)
        {
            Console.WriteLine(name + ":");
            foreach(var s in arr)
            {
                Console.Write(s + " ");
            }
            Console.WriteLine();
        }
    }
}
