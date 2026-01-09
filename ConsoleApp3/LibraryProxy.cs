using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class LibraryProxy : ILibraryFacade
    {
        private readonly ILibraryFacade _realLibrary;
        private readonly string _currentUserRole;

        public LibraryProxy(ILibraryFacade realLibrary, string userRole)
        {
            _realLibrary = realLibrary;
            _currentUserRole = userRole;
        }

        public string ShowCatalog()
        {
            return _realLibrary.ShowCatalog();
        }

        public string SearchBooks(string keyword)
        {
            return _realLibrary.SearchBooks(keyword);
        }

        public string BorrowBook(string title, string user)
        {
            return _realLibrary.BorrowBook(title, user);
        }

        public string ReturnBook(string title, string user)
        {
            return _realLibrary.ReturnBook(title, user);
        }

        // PROTECTED METHOD
        public void AddBook(Book book)
        {
            if (_currentUserRole != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Access denied. Only administrators can modify the catalog.");
            }

            _realLibrary.AddBook(book);
        }

    }

}
