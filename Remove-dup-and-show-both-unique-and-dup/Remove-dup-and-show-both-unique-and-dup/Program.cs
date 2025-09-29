using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_dup_and_show_both_unique_and_dup
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input =Console.ReadLine();

            int[] freq = new int[256];
             
            foreach(char c in input)
            {
                freq[c]++;

            }
            string wihtoutdup = " ";
            string duplicate = " ";
            string unique = " ";
            foreach(char c in input)
            {
                if(wihtoutdup.IndexOf(c)==-1)
                {
                    wihtoutdup += c;
                }
            }
            for(int i=0;i<freq.Length;i++)
            {
                if (freq[i]>1)
                {
                    duplicate += (char)i;
                }
                else if (freq[i]== 1)
                {
                    unique += (char)i;
                }
            }
            Console.WriteLine("Without Duplicate=" + wihtoutdup);
            Console.WriteLine("Duplicate char="+duplicate);
            Console.WriteLine("Unique char="+unique);
        }
    }
}
