using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace ConsoleApp1
{

    class Chef


    {
        public void MakeChicken()
        {

            Console.WriteLine("The Chef makes chicken");


        }

        public void MakeSalad()
        {

            Console.WriteLine("The Chef makes salad");


        }

        public virtual void MakeSpacialDish()
        {

            Console.WriteLine("The Chef makes bbq ribs");


        }
    }

}