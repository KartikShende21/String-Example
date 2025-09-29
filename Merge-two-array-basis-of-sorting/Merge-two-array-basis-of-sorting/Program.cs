using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Merge_two_array_basis_of_sorting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First Array");
            string[]arr1= Console.ReadLine().Split(' ',(char)StringSplitOptions.RemoveEmptyEntries);


            Console.WriteLine("Enter your Second Array");
            string[] arr2 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);


            Console.WriteLine("Array first before merge");
            PrintArray(arr1);

            Console.WriteLine("array second before merged");
            PrintArray(arr2);

            string[] merge = new string[arr1.Length + arr2.Length];

            arr1.CopyTo(merge,0);
            arr2.CopyTo(merge,arr1.Length);

            Console.WriteLine("Merged Array Sorting");

            PrintArray(merge);
            Array.Sort(merge);
            Console.WriteLine("Merged array after sorting");
            PrintArray(merge);
        }
        static void PrintArray( string[] arr)
        {
            foreach (var s in arr)
            {
                Console.Write(s + " ");

            }
            Console.WriteLine();

        }
    }
}
