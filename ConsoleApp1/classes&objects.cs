using System;

namespace ConsoleApp1
{
    class classesAndObjects
    {
        public static void learn()
        {

            Book book1 = new Book("Harry Poter", "JK Rowlings", 400);

            Book book2 = new Book("Lord of the rings", "Tolkein", 900);
            book2.title = "the hobbit";

            Console.WriteLine(book2.title);


            Console.ReadLine();
        }
    }
}