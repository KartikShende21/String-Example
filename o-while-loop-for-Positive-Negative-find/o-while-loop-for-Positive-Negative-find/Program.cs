using System;

namespace WhileLoop_PositiveNegative
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input;

            do
            {
                Console.WriteLine("Enter a number (0 to stop): ");
                input = int.Parse(Console.ReadLine());

                if (input > 0)
                    Console.WriteLine("Positive number");
                else if (input < 0)
                    Console.WriteLine("Negative number");

            } while (input != 0);

            Console.WriteLine("Program ended.");
        }
    }
}
