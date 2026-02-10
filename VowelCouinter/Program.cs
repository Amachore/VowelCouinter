/*
Challenge
Problem:
Create a program that asks the user for a sentence and then counts how many vowels (a, e, i, o, u) are in it.
*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VowelCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();
            int count = 0;

            foreach (char ch in sentence)
            {
                if ("aeiouAEIOU".Contains(ch))
                {
                    count++;
                }
            }

            Console.WriteLine("Number of vowels: " + count);
        }
    }
}
