using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Show_dup_char_using_collecton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your string");
            string input=Console.ReadLine();

            Dictionary<char,int> freq= new Dictionary<char,int>();

            string duplicate = "";
            foreach (char c in input)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c]=1;
            }
            foreach(var kv in freq)
            {
                if (kv.Value > 1)
                    duplicate += kv.Key;
            }
            Console.WriteLine("Duplicate char using collection="+duplicate);
        }
    }
}
