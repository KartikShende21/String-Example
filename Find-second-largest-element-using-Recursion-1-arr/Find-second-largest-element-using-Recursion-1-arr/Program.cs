using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_second_largest_element_using_Recursion_1_arr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string array");
            string[]arr=Console.ReadLine().Split(' ');

            Console.WriteLine("Array Element");
            PrintArray(arr);

            string largest = FindLargest(arr, arr.Length);
            string SecondLargest = FindSecondLargest(arr, arr.Length, largest);

            Console.WriteLine($"Second Largest Element (lexicographically):{SecondLargest}");
                                    
        }

        //Recursion function for find largest string
        static string FindLargest(string[]arr,int n)
        {
            if (n == 1) return arr[0];
            string largestsofar = FindLargest(arr, n - 1);
            return string.Compare(arr[n - 1], largestsofar) > 0 ? arr[n - 1] : largestsofar;

        }

        //recursion function for second largest

        static string FindSecondLargest(string[] arr , int n,string largest)
        {
            if (n == 1) return " ";

            string SecondLargestsofar=FindSecondLargest(arr,n- 1 , largest);

            //Skip the largest element

            if (arr[n-1]==largest)
                return SecondLargestsofar;
            if (SecondLargestsofar == " ")
                return arr[n - 1];

            return string.Compare(arr[n-1], SecondLargestsofar)>0 ? arr[n-1] : SecondLargestsofar;
        }

        // Print Array Function
        static void PrintArray(string[] arr)
        {
            foreach (var item in arr)
                Console.Write(item + " ");
            Console.WriteLine();        }
    }
}