using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Find_longest_Element_in_2_array_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First String");
            string[]arr1=Console.ReadLine().Split(' ');


            Console.WriteLine("Enter your Second String");
            string[] arr2 = Console.ReadLine().Split(' ');

            Console.WriteLine("First Array");
            PrintArray(arr1);

            Console.WriteLine("Second Array");
            PrintArray(arr2);
            

            string longest1=FindLongest(arr1,arr1.Length);

            string longest2= FindLongest(arr2,arr2.Length);

            string FinalLongest=longest1.Length>longest2.Length ? longest1 : longest2;

            Console.WriteLine($"Longest string :{FinalLongest}(Length:{FinalLongest.Length})");
        }
        
        //Recursion function
        static string FindLongest(string[]arr,int n)
        {
            if (n == 1) return arr[0];

            string longestsofar=FindLongest(arr,n-1);

            return arr[n-1].Length>longestsofar.Length ? arr[n-1] : longestsofar;
        }
        //Print Array functon

        static void PrintArray(string[]arr)
        {
            foreach (var item in arr)
                Console.Write(item + " ");
            Console.WriteLine();
        }
    }
}
