using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace largest_element_in_2_string_array_Recursion_use
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First Array");
            string[]arr1=Console.ReadLine().Split(' ');

            Console.WriteLine("Enter Your Second Array");
            string[]arr2=Console.ReadLine().Split(' ');

            Console.WriteLine("Array 1");
            PrintArray(arr1);

            Console.WriteLine("Array 2");
            PrintArray(arr2);


            string largest1 = FindLargestLexi(arr1, arr1.Length);

            string largest2 = FindLargestLexi(arr2,arr2.Length); 
            
            string FinalLargest=string.Compare(largest1, largest2)>0 ? largest1: largest2;

            Console.WriteLine($"Largest string (lexicographically):{FinalLargest}");

        }

        // recursion function

        static string FindLargestLexi(string[]arr,int n)
        {
            if (n == 1) return arr[0];

            string largestsofar = FindLargestLexi(arr, n - 1);

            return string.Compare(arr[n-1],largestsofar)> 0 ? arr[n-1] : largestsofar;
        }

        static void PrintArray(string[] arr)
        {
            foreach(var item in arr)

                    Console.WriteLine(item+" ");
            Console.WriteLine();
        }
    }
}
