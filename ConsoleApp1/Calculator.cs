using System;

namespace ConsoleApp1
{
    class Calculator
    {
        // Topic: Calculator - basic calculator using user input
        // To run: Call Calculator.Learn() from Program.cs

        public static void Learn()
        {
            // Integer calculator
            Console.Write("Enter first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(num1 + " + " + num2 + " = " + (num1 + num2));
            Console.WriteLine(num1 + " - " + num2 + " = " + (num1 - num2));
            Console.WriteLine(num1 + " * " + num2 + " = " + (num1 * num2));
            Console.WriteLine(num1 + " / " + num2 + " = " + (num1 / num2));
        }

        // Also show double calculator
        public static void LearnDouble()
        {
            Console.Write("Enter first decimal number: ");
            double num4 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second decimal number: ");
            double num5 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(num4 + " + " + num5 + " = " + (num4 + num5));
        }
    }
}
