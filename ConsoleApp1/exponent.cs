using System;

namespace ConsoleApp1
{

    class Exponents
    {
        public static void learn()

        {

            Console.WriteLine(GetPow(3, 3));
            Console.ReadLine();
        }
        static int GetPow(int baseNum, int powNum)
        {
            int result = 1;

            for (int i = 0; i < powNum; i++)
            {
                result = result * baseNum;
            }
            return result;

        }
    }

}