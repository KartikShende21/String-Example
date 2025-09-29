using System;

namespace Find_largest_element_in_string_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your String");
            string[] arr = Console.ReadLine().Split(' ');

            Console.WriteLine("Array Elements:");
            PrintArray(arr);

            string largeLexi = FindLargestLexi(arr, arr.Length);
            Console.WriteLine($"Largest string (Lexicographically): {largeLexi}");

            string largest = FindLargest(arr, arr.Length);
            Console.WriteLine($"Largest string (by length): {largest} ({largest.Length} Characters)");
        }

        // Recursion function to find lexicographically largest string
        static string FindLargestLexi(string[] arr, int n)
        {
            if (n == 1)
                return arr[0];

            string largestSoFar = FindLargestLexi(arr, n - 1);

            return string.Compare(arr[n - 1], largestSoFar) > 0 ? arr[n - 1] : largestSoFar;
        }

        // Recursion function to find largest string by length
        static string FindLargest(string[] arr, int n)
        {
            if (n == 1)
                return arr[0];

            string largestSoFar = FindLargest(arr, n - 1);

            return arr[n - 1].Length > largestSoFar.Length ? arr[n - 1] : largestSoFar;
        }

        static void PrintArray(string[] arr)
        {
            foreach (string s in arr)
                Console.WriteLine(s);
            Console.WriteLine();
        }
    }
}
