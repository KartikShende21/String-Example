using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_two_string_array_using_itration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First String Array");
            string[] arr1 = Console.ReadLine().Split(' ',(char) StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Enter your Second String Array");
            string[] arr2 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Before Swapping ");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);

            string[] temp = arr1;
            arr1 = arr2;
            arr2=temp;

            Console.WriteLine("After Swaping Of Array");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);

        }

        static void PrintArray(string name , string[] arr)
        {
            Console.Write(name, ":");
            foreach(var s in arr)
            {
                Console.Write(s + " ");

            }
            Console.WriteLine();
        }
    }
}
