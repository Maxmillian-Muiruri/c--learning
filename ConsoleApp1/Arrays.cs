using System;

namespace ConsoleApp1
{
    class Arrays
    {
        // Topic: Arrays - storing multiple values
        // To run: Call Arrays.Learn() from Program.cs

        public static void Learn()
        {
            // Array with initial values
            int[] luckyNumbers = { 4, 8, 15, 16, 23, 42 };

            // Modify an element
            luckyNumbers[1] = 900;

            // Access elements
            Console.WriteLine("First lucky number: " + luckyNumbers[0]);
            Console.WriteLine("Second lucky number (modified): " + luckyNumbers[1]);
            Console.WriteLine("Third lucky number: " + luckyNumbers[2]);

            // String array with fixed size
            string[] friends = new string[5];
            friends[0] = "Jim";
            friends[1] = "Max";

            Console.WriteLine("Friend 0: " + friends[0]);
            Console.WriteLine("Friend 1: " + friends[1]);

            // Loop through array
            Console.WriteLine("All lucky numbers:");
            for (int i = 0; i < luckyNumbers.Length; i++)
            {
                Console.WriteLine(luckyNumbers[i]);
            }
        }
    }
}
