using System;
using System.ComponentModel;

namespace ConsoleApp1
{
    class exceptionsHandling
    {
        public static void learn()
        {

            try
            {

                Console.WriteLine("enter a number:");
                int num1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("enter another number: ");
                int num2 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine(num1 / num2);
            }
            catch (DivideByZeroException e)
            {

                Console.WriteLine(e.Message);
            }
            catch (FormatException e)
            {
                Console.WriteLine(e.Message);
            }



            Console.ReadLine();



        }
    }
}