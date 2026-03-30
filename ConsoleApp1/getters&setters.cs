using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace ConsoleApp1
{

    class gettersSetters
    {
        public static void learn()
        {
            Movie avengers = new Movie("avengers", "joss whedon", "PG -13");
            Movie shrek = new Movie("shrek", "Adam Adamson", "PG");

               shrek.Rating = "R";
            Console.WriteLine(shrek.Rating);

            Console.ReadLine();
        }
    }

}