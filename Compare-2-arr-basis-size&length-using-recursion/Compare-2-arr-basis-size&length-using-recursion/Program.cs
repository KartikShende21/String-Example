using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compare_2_arr_basis_size_length_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First Array=");
            string[ ] arr1=Console.ReadLine().Split(' ',(char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Enter your second Array=");
            string[] arr2 = Console.ReadLine().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("\n Classifiynig First Array");
            ClassifiyRecursion(arr1, 0);

            Console.WriteLine("\n Classifiying second array");
            ClassifiyRecursion(arr2, 0);

        }

        static void ClassifiyRecursion(string[] arr, int index)
        {
            if (index >= arr.Length)
                return;
            string s= arr[index];

            if (s.All(char.IsDigit))
                Console.WriteLine($"{s}-->Only Digits");

            else if (s.All(ch => !char.IsLetterOrDigit(ch)))
                Console.WriteLine($"{s}--> String with Digits");

            else if (s.Any(ch => !char.IsLetterOrDigit(ch)))
                Console.WriteLine($"{s}-->String with spacial char");
            else
                Console.WriteLine($"{s}-->Pure String ");

            ClassifiyRecursion(arr, index+1);
        }
    }
}
