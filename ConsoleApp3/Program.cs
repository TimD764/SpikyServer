// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            //TestComposite();
            TestDecorator();
            Console.ReadKey();
        }

        private static void TestComposite() 
        {
            BookCategory allbooks = new BookCategory();
            BookCategory fiction = new BookCategory();
            BookCategory documentary = new BookCategory();
            BookCategory hobbies = new BookCategory();

            fiction.Add(new Book("Alice in Wonderland", "Good children book"));
            documentary.Add(new Book("Life of Winston Cherchill", "Biografy"));
            hobbies.Add(new Book("Big Hobby Book", "All hobbies"));

            allbooks.Add(fiction);
            allbooks.Add(documentary);
            allbooks.Add(hobbies);
            allbooks.Add(new Book("Simple Book", "Book without category"));

            Console.WriteLine(allbooks.Display());
        }

        private static void TestDecorator()
        {
            Book jj = new Book("df", "dfff");
            BookCategory allbooks = new BookCategory();
            jj = new BookDecorator(jj, "Beautiful", "Great");

            allbooks.Add(jj);

            Console.WriteLine(allbooks.Display());

        }
    }

}
