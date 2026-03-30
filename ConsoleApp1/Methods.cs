using System;

namespace ConsoleApp1
{
    class Methods
    {
        // Topic: Methods - reusable blocks of code
        // To run: Call Methods.Learn() from Program.cs

        public static void Learn()
        {
            // Calling methods with different parameters
            SayHi("Max", 23);
            SayHi("John", 20);
            SayHi("Peter", 18);

            // Using return values
            int cubeResult = Cube(5);
            Console.WriteLine("Cube of 5 = " + cubeResult);

            int squareResult = Square(7);
            Console.WriteLine("Square of 7 = " + squareResult);
        }

        // Method with no return value (void)
        static void SayHi(string name, int age)
        {
            Console.WriteLine("Hello user " + name + " you are " + age + " years old");
        }

        // Method with return value
        static int Cube(int num)
        {
            int result = num * num * num;
            return result;
        }

        // Method with return value - square
        static int Square(int num)
        {
            return num * num;
        }
    }
}
