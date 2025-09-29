using System;

namespace Find_word_count_in_sentence_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence");
            string input = Console.ReadLine();

            int wordcount = CountwordsRecursion(input, 0, false);

            Console.WriteLine("Word count = " + wordcount);
        }

        // recursion function for count words
        static int CountwordsRecursion(string str, int index, bool inword)
        {
            if (index == str.Length)
            {
                // if sentence ends while in a word, count that word
                return inword ? 1 : 0;
            }

            char current = str[index];

            if (char.IsWhiteSpace(current))
            {
                // end of word, reset inword
                return CountwordsRecursion(str, index + 1, false);
            }
            else
            {
                if (!inword)
                {
                    // starting a new word
                    return 1 + CountwordsRecursion(str, index + 1, true);
                }
                else
                {
                    // still inside a word
                    return CountwordsRecursion(str, index + 1, true);
                }
            }
        }
    }
}
