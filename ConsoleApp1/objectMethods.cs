using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace ConsoleApp1
{

    class objectMethods
    {
        public static void learn()
        {
            Students student1 = new Students("jim", "bussiness", 1.8);
            Students student2 = new Students("pam", "art", 3.6);

            Console.WriteLine(student1.HasHonours());
            Console.WriteLine(student2.HasHonours());


            Console.ReadLine();
        }
    }

}