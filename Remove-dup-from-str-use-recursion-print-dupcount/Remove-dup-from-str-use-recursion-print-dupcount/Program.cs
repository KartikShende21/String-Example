using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_dup_from_str_use_recursion_print_dupcount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input = Console.ReadLine();

            Console.WriteLine("Input=" + input);

            Console.WriteLine("Duplicate charector with count using recursion method");

            PrintDuplicate(input, 0);
            string WithDuplicate = RemoveDuplicate(input, 0," ");

            Console.WriteLine("After removing duplicate ="+WithDuplicate);


        }

        //recursion function to print duplicate count 

        static void PrintDuplicate (string str , int index)
        {
            if (index >= str.Length)
                return;

            char current= str[index];
            int count = 0;

            for ( int i = 0; i<str.Length; i++ )
            {
                if(str[i] == current )
                {
                    count++;
                }

            }
            // Print only one( at first occurence) if duplicate

            if(count>1 && str.IndexOf(current) == index)
            {
                Console.WriteLine($"{current}={count}");
            }

            //recursion call for next charector

            PrintDuplicate(str, index + 1);
        }
        //Recursion method for Removing Duplicate

        static string RemoveDuplicate (string str, int index, string result)
        {
            if (index >= str.Length)
                return result;

            char cureent = str[index];
            if(result.IndexOf(cureent)==-1)
            {
                result += cureent;
            }

            return RemoveDuplicate(str, index+1, result);
        }


    }
}
