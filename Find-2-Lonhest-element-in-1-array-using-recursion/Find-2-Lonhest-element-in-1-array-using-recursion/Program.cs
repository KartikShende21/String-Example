using System;

namespace Find_2_Longest_element_in_1_array_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string[] arr = Console.ReadLine().Split(' ');

            Console.WriteLine("Array Elements:");
            PrintArray(arr);

            string longest = FindLongest(arr, arr.Length);
            string secondlongest = FindSecondLongest(arr, arr.Length, longest);

            if (secondlongest != null)
                Console.WriteLine($"Second longest string: {secondlongest} (Length: {secondlongest.Length})");
            else
                Console.WriteLine("No second longest string found.");
        }

        static string FindLongest(string[] arr, int n)
        {
            if (n == 1) return arr[0];

            string longestSoFar = FindLongest(arr, n - 1);

            return arr[n - 1].Length > longestSoFar.Length ? arr[n - 1] : longestSoFar;
        }

        static string FindSecondLongest(string[] arr, int n, string longest)
        {
            if (n == 0) return null;  // base case

            string secondSoFar = FindSecondLongest(arr, n - 1, longest);

            // skip words that are same length as the longest
            if (arr[n - 1].Length == longest.Length) return secondSoFar;

            if (secondSoFar == null || arr[n - 1].Length > secondSoFar.Length)
                return arr[n - 1];
            else
                return secondSoFar;
        }

        static void PrintArray(string[] arr)
        {
            foreach (var item in arr)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }
}
