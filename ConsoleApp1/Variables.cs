using System;

namespace ConsoleApp1
{
    class Variables
    {
        // Topic: Variables - storing and using data
        // To run: Call Variables.Learn() from Program.cs

        public static void Learn()
        {
            string characterName = "John";
            int characterAge;
            characterAge = 35;

            Console.WriteLine("There once was a man named " + characterName);
            Console.WriteLine("He was " + characterAge + " years old");
            characterName = "Mike";

            Console.WriteLine("He really liked the name " + characterName);
            Console.WriteLine("But didn't like being " + characterAge);
            Console.WriteLine("But didn't like being " + characterAge);
        }
    }
}
