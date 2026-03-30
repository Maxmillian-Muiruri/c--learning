using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace ConsoleApp1
{

    class ItalianChef : Chef

    {

       public override void MakeSpacialDish()
        {

            Console.WriteLine("The Chef makes chicken parm");


        }
        public void MakePasta()
        {
            Console.Write("The Chef makes Pasta");

        }



    }

}