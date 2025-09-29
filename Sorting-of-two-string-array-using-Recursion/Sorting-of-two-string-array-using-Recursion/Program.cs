using System;

namespace Sorting_of_two_string_array_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first Array");
            string[] arr1 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Enter your Second Array");
            string[] arr2 = Console.ReadLine().Split(' ',(char) StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Before sorting");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);

            RecursionSort(arr1, arr1.Length);
            RecursionSort(arr2, arr2.Length);

            Console.WriteLine("\nAfter sorting");
            PrintArray("Array 1", arr1);
            PrintArray("Array 2", arr2);
        }

        static void RecursionSort(string[] arr, int n)
        {
            if (n == 1)
                return;

            for (int i = 0; i < n - 1; i++)
            {
                if (string.Compare(arr[i], arr[i + 1]) > 0)
                {
                    string temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                }
            }

            RecursionSort(arr, n - 1);
        }

        static void PrintArray(string name, string[] arr)
        {
            Console.Write(name + ": ");
            foreach (var s in arr)
            {
                Console.Write(s + " ");
            }
            Console.WriteLine();
        }
    }
}
