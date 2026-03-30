using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace ConsoleApp1
{

    class Inheritance

    {
        public static void learn()
        {
            Chef chef = new Chef();

            chef.MakeChicken();
            chef.MakeSpacialDish();


            ItalianChef italianChef = new ItalianChef();

            italianChef.MakeChicken();
            italianChef.MakePasta();
            italianChef.MakeSpacialDish();



                        Console.ReadLine();



        }
    }

}



