using System;

namespace ConsoleApp1
{
    class Strings
    {
        // Topic: Strings - working with text
        // To run: Call Strings.Learn() from Program.cs

        public static void Learn()
        {
            // Basic string
            Console.WriteLine("Giraffe Academy");

            // Concatenation - combining strings
            Console.WriteLine("Giraffe Academy" + " is cool");

            // String methods
            string name = "Maxmillin";
            Console.WriteLine("Original: " + name);
            Console.WriteLine("Length: " + name.Length);
            Console.WriteLine("ToUpper: " + name.ToUpper());
            Console.WriteLine("ToLower: " + name.ToLower());
            Console.WriteLine("Contains 'max': " + name.Contains("max"));

            // Indexing - accessing characters
            Console.WriteLine("First character: " + name[0]);

            // IndexOf - finding position
            Console.WriteLine("Index of 'n': " + name.IndexOf('n'));

            // Substring - extracting part of string
            Console.WriteLine("Substring from index 3, length 6: " + name.Substring(3, 6));
        }
    }
}
