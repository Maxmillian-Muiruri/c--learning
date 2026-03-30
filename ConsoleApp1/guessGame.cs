using System;

namespace ConsoleApp1
{
    class guessGame
    {

        public static void learn()
        {
            string secreatWord = "giraffe";

            string guess = "";
            int guessCount = 0;
            int guessLimit = 3;
            bool outOfGuesses = false;

            while (guess != secreatWord && !outOfGuesses)
            {
                if (guessCount < guessLimit)
                {
                    Console.Write("enter the guess: ");

                    guess = Console.ReadLine() ?? "";
                    guessCount++;
                }
                else
                {
                    outOfGuesses = true;
                }
            }

            if (outOfGuesses)
            {
                Console.Write("you lose!");
            }
            else
            {
                Console.Write("you win!");
            }


        }

    }


}