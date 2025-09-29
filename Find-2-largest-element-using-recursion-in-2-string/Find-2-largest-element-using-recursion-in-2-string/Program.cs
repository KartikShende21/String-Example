using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_2_largest_element_using_recursion_in_2_string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first array");
            string[] arr1 = Console.ReadLine().Split(' ');

            Console.WriteLine("Enter your second array");
            string[] arr2 = Console.ReadLine().Split(' ');

            Console.WriteLine("Array 1");
            PrintArray(arr1);

            Console.WriteLine("Array 2");
            PrintArray(arr2);

            // Find largest in each array
            string largest1 = FindLargest(arr1, arr1.Length);
            string largest2 = FindLargest(arr2, arr2.Length);

            // Largest among both arrays
            string globalLargest = string.Compare(largest1, largest2) > 0 ? largest1 : largest2;

            // Find second largest in each array (excluding the global largest)
            string second1 = FindSecondLargestRecursion(arr1, arr1.Length, globalLargest);
            string second2 = FindSecondLargestRecursion(arr2, arr2.Length, globalLargest);

            // Choose final second largest
            string globalSecond = null;
            if (second1 == null) globalSecond = second2;
            else if (second2 == null) globalSecond = second1;
            else globalSecond = string.Compare(second1, second2) > 0 ? second1 : second2;

            Console.WriteLine($"Second largest element in two arrays: {globalSecond}");
        }

        static string FindLargest(string[] arr, int n)
        {
            if (n == 1) return arr[0];

            string largerSoFar = FindLargest(arr, n - 1);
            return string.Compare(arr[n - 1], largerSoFar) > 0 ? arr[n - 1] : largerSoFar;
        }

        static string FindSecondLargestRecursion(string[] arr, int n, string largest)
        {
            if (n == 1)
            {
                if (arr[0] == largest) return null;
                return arr[0];
            }

            string secondSoFar = FindSecondLargestRecursion(arr, n - 1, largest);

            if (arr[n - 1] == largest) return secondSoFar;

            if (secondSoFar == null || string.Compare(arr[n - 1], secondSoFar) > 0)
                return arr[n - 1];
            else
                return secondSoFar;
        }

        static void PrintArray(string[] arr)
        {
            foreach (string s in arr) Console.Write(s + " ");
            Console.WriteLine();
        }
    }
    
}
