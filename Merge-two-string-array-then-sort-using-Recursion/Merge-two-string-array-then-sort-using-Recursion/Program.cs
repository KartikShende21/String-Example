using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Merge_two_string_array_then_sort_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first string array");
            string[] arr1=Console.ReadLine().Split(' ',(char)StringSplitOptions.RemoveEmptyEntries);


            Console.WriteLine("Enter your Second string array");
            string[] arr2 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);


            Console.WriteLine("Array FIrst Before Sort and Merge");
            PrintArray(arr1);

            Console.WriteLine("Arrray second Before sort and merge");
            PrintArray(arr2);


            string[] merged=new string[arr1.Length+arr2.Length];

            arr1.CopyTo(merged, 0);
            arr2.CopyTo(merged,arr1.Length);

            Console.WriteLine("Merged array before sorting");
            PrintArray(merged);


            RecursionSort(merged,merged.Length);

            Console.WriteLine("Merged arrat after sorting : ");
            PrintArray(merged);
        }
        static void RecursionSort(string[] arr,int n)
        {
            if (n == 1)
                return;

            for(int i=0;i<n-1;i++)
            {
                if (string.Compare(arr[i], arr[i+1])>0)
                {
                    string temp = arr[i];
                    arr[i]=arr[i+1];
                    arr[i+1]=temp;
                }

            }
            RecursionSort(arr,n-1);


        }
        static void PrintArray(string[]arr)
        {
            foreach(var s in arr)
            {
                Console.Write(s + " ");

            }
            Console.WriteLine();
        }

    }
}
