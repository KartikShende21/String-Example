using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace find_second_largest_element_2_array_of_string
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
            PrintAraay(arr1);

            Console.WriteLine("Array 2");
            PrintAraay(arr2);

            string largest1= FindLargest(arr1);
            string largest2 = FindLargest(arr2);
            string FinalLargest=string.Compare(largest1,largest2)>0 ? largest1  : largest2;

            string second1 = FindSecondLargest(arr1, largest1);
            string second2= FindSecondLargest(arr2, largest2);  

            string FinalSecondLargest=string.Compare(second1,second2)>0 ? second1 : second2;

            Console.WriteLine($"Second largest string (lexicographically):{FinalSecondLargest}");
        }
        static string FindLargest(string[]arr)
        {
            string largest = arr[0];

            foreach(var item in arr)
            {
                if(string.Compare(item,largest)>0)
                    largest = item;
               
            }
            return largest;
        }
        static string FindSecondLargest(string[]arr,string largest)
        {
            string second = null;
            foreach(var item in arr)
            {
                if (item == largest) continue;
                if(second == null || string.Compare(item,largest)>0) second = item;
            }
            return second;
        }
        static void PrintAraay(string[] arr)
        {
            foreach (var item in arr)
                Console.Write(item + " ");
            Console.WriteLine();
        }
    }
}
