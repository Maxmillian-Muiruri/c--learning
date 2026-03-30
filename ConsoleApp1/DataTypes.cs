using System;

namespace ConsoleApp1
{
    class DataTypes
    {
        // Topic: Data Types - different types of data in C#
        // To run: Call DataTypes.Learn() from Program.cs

        public static void Learn()
        {
            string phrase = "Giraffe Academy";
            char grade = 'C';
            int age = 30;
            double gpa = 3.2;
            bool isMale = false;
            bool isFemale = true;

            Console.WriteLine("String: " + phrase);
            Console.WriteLine("Char: " + grade);
            Console.WriteLine("Int: " + age);
            Console.WriteLine("Double: " + gpa);
            Console.WriteLine("Bool (isMale): " + isMale);
            Console.WriteLine("Bool (isFemale): " + isFemale);
        }
    }
}
