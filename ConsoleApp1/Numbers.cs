using System;

namespace ConsoleApp1
{
    class Numbers
    {
        // Topic: Numbers - working with numeric operations
        // To run: Call Numbers.Learn() from Program.cs

        public static void Learn()
        {
            // Modulus (remainder) operator
            Console.WriteLine("3 % 5 = " + (3 % 5));

            // String concatenation with numbers
            Console.WriteLine("Hello" + " " + "World");
            Console.WriteLine("Number: " + 42);
            Console.WriteLine("Decimal: " + 3.14);

            // Basic math operations
            Console.WriteLine("5 + 3 = " + (5 + 3));
            Console.WriteLine("10 - 4 = " + (10 - 4));
            Console.WriteLine("6 * 7 = " + (6 * 7));
            Console.WriteLine("20 / 4 = " + (20 / 4));
        }
    }
}
