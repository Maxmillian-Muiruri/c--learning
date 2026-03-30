using System;

namespace ConsoleApp1
{

    class simpleCalculator
    {
        public static void learn()
        {
            Console.Write("enter a number:");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("enter operator: ");
            string op = Console.ReadLine();

            Console.Write("enter a number:");
            double num2 = Convert.ToDouble(Console.ReadLine());

            if (op == "+")
            {
                Console.Write(num1 + num2);
            }
            else if (op == "-")
            {
                Console.WriteLine(num1 - num2);
            }
            else if (op == "/")
            {
                Console.WriteLine(num1 / num2);
            } else if (op == "*")
           {
            Console.WriteLine(num1 * num2);
           } else
           {
            Console.WriteLine("invalid operator");
           }


            Console.ReadLine();
        }
    }

}