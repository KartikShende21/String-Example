using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compare_two_array_string_theire_size_and_value
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first string array (space separated):");
            string[] arr1 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Enter your second string array (space separated):");
            string[] arr2 = Console.ReadLine().Split(' ',(char)StringSplitOptions.RemoveEmptyEntries);

            string MinString = arr1[0];
            string MaxString = arr1[0];
            string MinStringArray = "First Array";
            string MaxStringArray = "First Array";

            foreach(var s in arr1)
            {
                if(s.Length<MinString.Length)
                {
                    MinString = s;
                    MinStringArray = "First Array";

                }
                if (s.Length > MaxString.Length)
                {
                    MaxString = s;
                    MaxStringArray = "First Array";
                }

            }

            foreach(var s in arr2)
            {
                if(s.Length<MinString.Length)
                {
                    MinString= s;
                    MinStringArray = "Second Array";
                }
                if(s.Length>MaxString.Length)
                {
                    MaxString= s;
                    MaxStringArray = "Second Array";
                }
            }
            Console.WriteLine("String Compare");
            Console.WriteLine($"Minimun String:{MinString}(Length:{MinString.Length} in {MinStringArray}");
            Console.WriteLine($"Maximum STring :{MaxString}(Length:{MaxStringArray.Length} in {MaxStringArray}");


            string minArrayName ,  maxArrayName;

            string[ ] minArray, maxArray;

            if(arr1.Length<arr2.Length)
            {
                minArrayName = "FIrst Arrray";
                minArray = arr1;

                maxArrayName = "Second Array";
                maxArray = arr2;
            }
            else
            {
                minArrayName = "Second Array";
                minArray = arr2;

                maxArrayName = "First Array";
                maxArray = arr1;

            }

            Console.WriteLine("Array Size Compare");
            Console.WriteLine($"MinArray:{minArrayName}(Size:{minArray.Length})");

            PrintArray(minArray);
        }

        // Print array function

        static void PrintArray(string[] arr)
        {
            Console.Write("Element");
            foreach(var s in arr)
            {
                Console.Write(s + " ");
            }
            Console.WriteLine();
        }
    }
}
