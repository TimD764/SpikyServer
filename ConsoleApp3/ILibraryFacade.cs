using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public interface ILibraryFacade
    {
        string ShowCatalog();
        string SearchBooks(string keyword);
        string BorrowBook(string title, string user);
        string ReturnBook(string title, string user);

        // Admin operation
        void AddBook(Book book);
    }

}
