using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_two_string_array_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First Araay");
            string[] arr1 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Enter your First Araay");
            string[] arr2 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Before Swaping ");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);

            SwapingArrayRecursion(arr1, arr2, 0);
            Console.WriteLine("\n After Swaping");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);

        }
        //recursion function

        static void SwapingArrayRecursion(string[] arr1, string[] arr2, int index)
        {
            if (index >= Math.Min(arr1.Length, arr2.Length))
            {
                return;
            }

            string temp = arr1[index];
            arr1[index] = arr2[index];
            arr2[index] = temp;

            SwapingArrayRecursion(arr1, arr2, index + 1);
        }

        static void PrintArray(string name, string[] arr)
        {
            Console.WriteLine(name + ":");
            foreach(var s in arr)
            {
                Console.WriteLine(s + " ");
            }
            Console.WriteLine();
        }
    }       
}
