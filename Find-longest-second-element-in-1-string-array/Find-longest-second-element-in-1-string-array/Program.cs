using System;

namespace Find_longest_second_element_in_1_string_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string= ");
            string[] arr = Console.ReadLine().Split(' ');

            Console.WriteLine("Array Elements:");
            PrintArray(arr, 0);

            // Find longest using recursion
            string longest = FindLongest(arr, arr.Length);

            // Find second longest using recursion
            string secondLongest = FindSecondLongest(arr, arr.Length, longest);

            Console.WriteLine($"Second Longest element in string: {secondLongest} (Length: {secondLongest.Length})");
        }

        // Recursive function to find longest
        static string FindLongest(string[] arr, int n)
        {
            if (n == 1) return arr[0];

            string longestSoFar = FindLongest(arr, n - 1);

            return arr[n - 1].Length > longestSoFar.Length ? arr[n - 1] : longestSoFar;
        }

        // Recursive function to find second longest
        static string FindSecondLongest(string[] arr, int n, string longest)
        {
            if (n == 1)
            {
                if (arr[0] == longest) return null;
                return arr[0];
            }

            string secondSoFar = FindSecondLongest(arr, n - 1, longest);

            if (arr[n - 1] == longest) return secondSoFar;

            if (secondSoFar == null || arr[n - 1].Length > secondSoFar.Length)
                return arr[n - 1];
            else
                return secondSoFar;
        }

        // Recursive array printing
        static void PrintArray(string[] arr, int index)
        {
            if (index == arr.Length)
            {
                Console.WriteLine();
                return;
            }
            Console.Write(arr[index] + " ");
            PrintArray(arr, index + 1);
        }
    }
}
