using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compare_2_array_basis_of_size_value_Use_Itration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First Sentence");
            string[] arr1 = Console.ReadLine().Split(' ',(char) StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine();

            Console.WriteLine("Enter your Second Sentence");
            string[] arr2=Console.ReadLine().Split(' ',(Char)StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine();

            string MinString = arr1[0];
            string MaxString = arr1[0];
            string MinStringArray = "First Array";
            string MaxStringArray = "First Array";

            foreach (var s in arr1)
            {
                if(s.Length<MinString.Length)
                {
                    MinString = s;
                    MinStringArray = "First Array";
                }

                if(s.Length>MaxString.Length)
                {
                    MaxString = s;
                    MaxStringArray = "First Array";

                }

            }
            foreach(var s in arr2)
            {
                if (s.Length < MinString.Length)
                {
                    MinString = s;
                    MinStringArray = "Second array";
                }
                if(s.Length > MaxString.Length)
                {
                    MaxString = s;
                    MaxStringArray = "Second Array";
                }
            }

            Console.WriteLine("--------String Comparisiom--------");
            Console.WriteLine();
            Console.WriteLine($"Minimum String : {MinString}(Length:{MinString.Length}) In {MinStringArray}");
            Console.WriteLine();
            Console.WriteLine($"Maximum String : {MaxString}(Length:{MaxString.Length} IN {MaxStringArray}");
            Console.WriteLine();

            string minArrayName, maxArrayName;
            string[] minArray, maxArray;
            if(arr1.Length < arr2.Length)
            {
                minArrayName = "First Array";
                minArray = arr1;

                maxArrayName = "Second Array";
                maxArray= arr2;
            }
            else
            {
                minArrayName = "Second Array";
                minArray = arr2;

                maxArrayName = "First Array";
                maxArray = arr1;
            }
            Console.WriteLine("------------Array Size Comparesion-------------");
            Console.WriteLine($"Min Array :{minArrayName}(Size:{minArray.Length})");
            Console.WriteLine();

            PrintArray(minArray);

            Console.WriteLine($"Max Array : {maxArrayName} (Size: {maxArray.Length})");//For Confusion remove this line then max array not print
            Console.WriteLine();
            PrintArray(maxArray);

            Console.WriteLine("Classification of value");
            Console.WriteLine();
            ClassifyValue(arr1, "First Array");
            Console.WriteLine();
            ClassifyValue(arr2, "Second Array");
            Console.WriteLine();

        }

        static void PrintArray(string[] arr)
        {
            Console.Write("Element");
            foreach(var s in arr)
            {
                Console.Write(s + " ");
            }
            Console.WriteLine();
        }
        static void ClassifyValue(string[] arr, string arrName)
        {
            Console.WriteLine(arrName + ":");
            foreach(var s in arr)
            {
                if(s.All(char.IsDigit))
                {
                    Console.WriteLine($"{s}-->Only Digits");
                    Console.WriteLine();
                }
                else if(s.All(ch=>char.IsLetterOrDigit(ch)))
                {
                    Console.WriteLine($"{s}-->Only Spacial char");
                    Console.WriteLine();
                }
                else if(s.Any(char.IsDigit) && s.Any(char.IsLetter))
                {
                    Console.WriteLine($"{s}-->String With Digits");
                    Console.WriteLine();
                }
                else if(s.Any(ch=>char.IsLetterOrDigit(ch)))
                {
                    Console.WriteLine($"{s}--> String With Spacial Charectoer");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"{s}--> Pure STring");
                    Console.WriteLine();
                }
            }
        }
    }
}
