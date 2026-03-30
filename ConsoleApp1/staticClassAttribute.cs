using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;



namespace ConsoleApp1
{

    class staticClass
    {
        public static void learn()
        {
        Song holiday = new Song("Holiday", "Green Day", 200);
        Console.WriteLine(Song.songCount);

        Song Kashmir = new Song("Kashmir", "Led Zeppelin", 150);
        Console.WriteLine(Kashmir.getSongCount());

    //    Console.WriteLine(Kashmir.title);


        Console.ReadLine();
        }
    }

}