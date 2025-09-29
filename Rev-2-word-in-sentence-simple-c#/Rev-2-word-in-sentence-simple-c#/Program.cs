using System;

namespace Rev_2_word_in_sentence_simple_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your sentence:");
            string input = Console.ReadLine();

            string result = "";
            string temp = "";
            int wordcount = 0;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (c == ' ' || i == input.Length - 1)
                {
                    if (i == input.Length - 1) temp += c; // add last char if not space

                    if (wordcount == 1) // second word
                    {
                        string reverse = "";
                        for (int j = temp.Length - 1; j >= 0; j--)
                        {
                            reverse += temp[j];
                        }
                        result += reverse;
                    }
                    else
                    {
                        result += temp;
                    }

                    if (c == ' ')
                    {
                        result += " ";
                        wordcount++;
                        temp = "";
                    }
                }
                else
                {
                    temp += c;
                }
            }

            Console.WriteLine("Output = " + result);
        }
    }
}
