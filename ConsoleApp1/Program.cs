
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;




namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            // UNCOMMENT ONE TOPIC AT A TIME TO RUN IT:

            // Variables.Learn();
            // DataTypes.Learn();
            // Strings.Learn();
            // Numbers.Learn();
            // Calculator.Learn();
            // MadLibs.Learn();
            // Arrays.Learn();
            // IfStatements.Learn();
            // IfStatements.LearnComparisons();
            // Methods.Learn();
            // simpleCalculator.learn();
            // switchStatements.learn();
            // whileLoops.learn();
            // guessGame.learn();
            // forLoopss.learn();
            // Exponents.learn();
            // Arrays2D.learn();
            // exceptionsHandling.learn();
            // classesAndObjects.learn();
            // objectMethods.learn();
            // gettersSetters.learn();
            // staticClass.learn();
            Inheritance.learn();




            // ORIGINAL CODE BELOW (commented parts from your learning)
            // Console.WriteLine("Hello, World!");
            // Console.WriteLine("   /  |");

            // Console.WriteLine("  /   |");

            // Console.WriteLine(" /    |");

            // Console.WriteLine("/     |");
            // Console.WriteLine("------");




            // //variables 

            // string characterName = "John";
            // int characterAge;
            // characterAge = 35;

            // Console.WriteLine("there once was a man named" + characterName);
            // Console.WriteLine("he was " + characterAge + " years old");
            // characterName = "mike";

            // Console.WriteLine("he really liked the name" + characterName);
            // Console.WriteLine("but didnt like being" + characterAge);
            // Console.WriteLine("but didnt like being" + characterAge);


            // //datatypes
            // string phrase = "giraffe academy";
            // char grade = 'C';
            // int age = 30;
            // double gpa = 3.2;
            // bool isMale = false;
            // bool isFemale = true;

            // Console.WriteLine("false");



            // //strings
            // Console.WriteLine("giraffe Academy");

            // //concatination
            // Console.WriteLine("giraffe Academy" + " is cool");

            // //character in a string 
            // string name = "maxmillin";
            // Console.WriteLine(name.Length);
            // //methods 
            // Console.WriteLine(name.ToUpper());
            // Console.WriteLine(name.ToLower());
            // Console.WriteLine(name.Contains("max"));

            // //indexing
            // Console.WriteLine(name[0]);
            // //index of 
            // Console.WriteLine(name.IndexOf('n'));
            // //substring
            // Console.WriteLine(name.Substring(3, 6));


            // //NWORKING WITH NUMMBERS 

            // Console.WriteLine(3 % 5);
            // Console.WriteLine(" hello" + " name");
            // Console.WriteLine(" hello" + " name");



            // // basic calculator

            // // int num = BitConverter.ToUInt32("45");
            // // Console.WriteLine(num + 6);


            // Console.Write("enter a number:");
            // int num1 = Convert.ToInt32(Console.ReadLine());
            // Console.Write("enter a number:");
            // int num2 = Convert.ToInt32(Console.ReadLine());

            // Console.WriteLine(num1 + num2);




            // Console.Write("enter a number:");
            // double num4 = Convert.ToDouble(Console.ReadLine());
            // Console.Write("enter a number:");
            // double num5 = Convert.ToDouble(Console.ReadLine());

            // //building a mad lips game

            // string color, pluralNoun, celebrity;
            // Console.Write("Enter a colo:r");
            // color = Console.ReadLine();

            // Console.Write("Enter a plural noun: ");
            // pluralNoun = Console.ReadLine();

            // Console.Write("Enter a celebrity: ");
            // celebrity = Console.ReadLine();

            // Console.WriteLine("Roses are " + color);
            // Console.WriteLine(pluralNoun + " are blue");
            // Console.WriteLine("I love" + celebrity);

            // //ARRAYS

            // int[] luckyNumbers = { 4, 8, 15, 16, 23, 42 };
            // luckyNumbers[1] = 900;
            // string[] friends = new string[5];
            // friends[0] = "jim";
            // friends[0] = "max";


















            // Console.WriteLine("");
            // Console.WriteLine("");

            //ifstatement

            // bool isMale = false;
            // bool isTall = true;

            // if (isMale && isTall)
            // {

            //     Console.WriteLine("you are a tall  male");
            // }
            // else if (isMale && !isTall)
            // {

            //     Console.WriteLine("you are a short male");


            // }
            // else if (!isMale && isTall)
            // {

            //     Console.WriteLine("you are not a male but you are tall");


            // }
            // else
            // {
            //     Console.WriteLine("you are not male and you are  not tall");

            // }

            // // comparison in if statement

            // Console.WriteLine(GetMax(279, 10, 40));

            // Console.ReadLine();











            // //METHODS   BLOCK of code where we can perform a specific task
            // SayHi("max", 23);
            // SayHi("john", 20);

            // SayHi("peter", 18);



            // Console.ReadLine();


            //return statement

            // int cubeNumber = cube(5);

            // Console.WriteLine(cubeNumber);
            // Console.ReadLine();

        }

        // COMPARISON IN IF STATEMENT 
        // static int GetMax(int num1, int num2, int num3)
        // {
        //     int result;
        //     if (num1 >= num2 && num1 >= num3)
        //     {
        //         result = num1;
        //     }
        //     else if (num2 >= num1 && num2 >= num3)
        //     {
        //         result = num2;
        //     }
        //     else
        //     {
        //         result = num3;
        //     }
        //     return result;
        // }

        // static int cube(int num)
        // {
        //     int result = num * num * num;
        //     return result;
        // }


        // static void SayHi(string name, int age)
        // {
        //     Console.WriteLine("hello user " + name + " you are " + age);
        // }

        // See https://aka.ms/new-console-template for more information
    }
}

