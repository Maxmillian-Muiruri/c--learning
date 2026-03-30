using System;

namespace ConsoleApp1
{
    class IfStatements
    {
        // Topic: If Statements - making decisions in code
        // To run: Call IfStatements.Learn() from Program.cs

        public static void Learn()
        {
            bool isMale = false;
            bool isTall = true;

            if (isMale && isTall)
            {
                Console.WriteLine("You are a tall male");
            }
            else if (isMale && !isTall)
            {
                Console.WriteLine("You are a short male");
            }
            else if (!isMale && isTall)
            {
                Console.WriteLine("You are not a male but you are tall");
            }
            else
            {
                Console.WriteLine("You are not male and you are not tall");
            }
        }

        // Comparison method used with IfStatements
        public static int GetMax(int num1, int num2, int num3)
        {
            int result;
            if (num1 >= num2 && num1 >= num3)
            {
                result = num1;
            }
            else if (num2 >= num1 && num2 >= num3)
            {
                result = num2;
            }
            else
            {
                result = num3;
            }
            return result;
        }

        // Run GetMax demo
        public static void LearnComparisons()
        {
            Console.WriteLine("GetMax(279, 10, 40) = " + GetMax(279, 10, 40));
            Console.WriteLine("GetMax(50, 100, 75) = " + GetMax(50, 100, 75));
            Console.WriteLine("GetMax(5, 5, 5) = " + GetMax(5, 5, 5));
        }
    }
}
