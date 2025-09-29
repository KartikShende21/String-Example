using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_dup_in_sentence_using_LINQ_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your Sentence");
            string input=Console.ReadLine().Replace(" ","");

            var duplicate = input.GroupBy(c => c)
                                .Where(g => g.Count() > 1)
                                .Select(g => new { charector =g.Key , Count = g.Count() });

            Console.WriteLine("Duplicate with counts using LINQ :");
            foreach(var d in duplicate)
            {
                Console.WriteLine($"{d.charector}={d.Count}");
            }
        }
    }
}
