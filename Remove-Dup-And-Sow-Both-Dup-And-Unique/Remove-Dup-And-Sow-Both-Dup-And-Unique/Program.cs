using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Dup_And_Show_Both_Dup_And_Unique
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input, unique = "", duplicate = "";
            Console.WriteLine("Enter your String");
            input = Console.ReadLine();

            foreach (char c in input)
            {
                bool duplicateExists = false;

                // check if already seen before
                foreach (char u in unique)
                {
                    if (c == u)
                    {
                        duplicateExists = true;
                        break;
                    }
                }

                if (!duplicateExists)
                {
                    unique += c;   // first time seeing the character
                }
                else
                {
                    bool alreadyInDuplicate = false;
                    foreach (char d in duplicate)
                    {
                        if (c == d)
                        {
                            alreadyInDuplicate = true;
                            break;
                        }
                    }
                    if (!alreadyInDuplicate)
                    {
                        duplicate += c;
                    }
                }
            }

            Console.WriteLine("Unique chars (first occurrences): " + unique);
            Console.WriteLine("Duplicate chars: " + duplicate);
        }
    }
}
