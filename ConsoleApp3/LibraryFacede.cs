using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class LibraryFacade : ILibraryFacade
    {
        private readonly BookCategory _catalog;
        private readonly IBookSearch _search;
        private readonly LoanService _loanService;
        private readonly UserService _userService;

        public LibraryFacade(BookCategory catalog)
        {
            _catalog = catalog;
            _search = new BookSearchAdapter(catalog); // Adapter used internally
            _loanService = new LoanService();
            _userService = new UserService();
        }

        public string ShowCatalog()
        {
            return _catalog.Display();
        }

        public string SearchBooks(string keyword)
        {
            return _search.Search(keyword);
        }

        public string BorrowBook(string title, string user)
        {
            if (!_userService.UserExists(user))
                return "Invalid user.";

            return _loanService.BorrowBook(title, user);
        }

        public string ReturnBook(string title, string user)
        {
            if (!_userService.UserExists(user))
                return "Invalid user.";

            return _loanService.ReturnBook(title, user);
        }

        // Admin operation
        public void AddBook(Book book)
        {
            _catalog.Add(book);
        }
    }

}
