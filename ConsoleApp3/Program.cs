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
            // TestDecorator();
            //TestAdapter();
            //TestFacade();
            //TestProxy();
            TestFlyweight();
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

        //private static void TestDecorator()
        //{
         //   Book jj = new Book("df", "dfff");
          //  BookCategory allbooks = new BookCategory();
          //  jj = new BookDecorator(jj, "Beautiful", "Great");
//
 //           allbooks.Add(jj);
//
 //           Console.WriteLine(allbooks.Display());
//
 //       }
//
//        private static void TestAdapter()
        {
            Book cc = new Book("Clean Code", "Robert Martin");
            BookCategory allbooks = new BookCategory();
            allbooks.Add(cc);

            IBookSearch search = new BookSearchAdapter(allbooks);

            Console.WriteLine("Search results:");
            Console.WriteLine(search.Search("Clean"));

          

           // Console.WriteLine(allbooks.Display());

        }

        /*
        private static void TestFacade()
        {
            Book cc = new Book("Clean Code", "Robert Martin");
            Book c4 = new Book("Design Patterns", "Great4");
            BookCategory catalog= new BookCategory();
            catalog.Add(cc);
            catalog.Add(c4);


            ILibraryFacade library = new LibraryFacade(catalog);

            Console.WriteLine("=== Catalog ===");
            Console.WriteLine(library.ShowCatalog());

            Console.WriteLine("=== Search ===");
            Console.WriteLine(library.SearchBooks("Clean"));

            Console.WriteLine("=== Borrow ===");
            Console.WriteLine(library.BorrowBook("Clean Code", "Alice"));

            Console.WriteLine("=== Return ===");
            Console.WriteLine(library.ReturnBook("Clean Code", "Alice"));



            // Console.WriteLine(allbooks.Display());

        }
        */
        /*
        private static void TestProxy()
        {
            BookCategory catalog = new BookCategory();
      

            ILibraryFacade realLibrary = new LibraryFacade(catalog);

            // User with ADMIN role
            ILibraryFacade adminLibrary =
                new LibraryProxy(realLibrary, "Admin");

            adminLibrary.AddBook(new Book("Clean Code", "Robert Martin"));

            // User with USER role
            ILibraryFacade userLibrary =
                new LibraryProxy(realLibrary, "User");

            Console.WriteLine(userLibrary.ShowCatalog());

            try
            {
                userLibrary.AddBook(new Book("Unauthorized Book", "Unknown" ));
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        */
        private static void TestFlyweight()
        {
            BookMetadataFactory metadataFactory = new BookMetadataFactory();

            var cleanCodeMetadata =
                metadataFactory.GetMetadata("Robert Martin", "Prentice Hall");

            var patternsMetadata =
                metadataFactory.GetMetadata("GoF", "Addison-Wesley");

            BookCategory catalog = new BookCategory();

            ILibraryFacade realLibrary = new LibraryFacade(catalog);


            ILibraryFacade adminLibrary = new LibraryProxy(realLibrary, "Admin");


            adminLibrary.AddBook(
                new Book("Clean Code", "Description CleanCode", cleanCodeMetadata));

            adminLibrary.AddBook(
                new Book("Clean Architecture", "Description Clean Architecture", cleanCodeMetadata)); // SAME flyweight

            adminLibrary.AddBook(
                new Book("Design Patterns", "Description Paterns", patternsMetadata));

        }
    }

}
