using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_largest_element_in_2_string_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First araay");
            string[]arr1=Console.ReadLine().Split(' ');

            Console.WriteLine("Enter your second array");
            string[]arr2=Console.ReadLine().Split(' ');

            Console.WriteLine("First Array");
            PrintArray(arr1);

            Console.WriteLine("Secons array");
            PrintArray(arr2);


            string largest=FindLargestLexi(arr1,arr2);
            Console.WriteLine($"Largest String(By Lexicographically):{largest}");
        }

        static string FindLargestLexi(string[] arr1,string[] arr2)
        {
            string largest = arr2[0];
            foreach (var s in arr1)
                if (string.Compare(s,largest) > 0)
                    largest = s;

            foreach(var s in arr2)
                if(string.Compare(s,largest)>0)
                    largest = s;
            return largest;
        }
        static void PrintArray(string[]arr)
        {
            foreach (var item in arr)
                Console.Write(item + " ");
            Console.WriteLine();
        }
    }
}
