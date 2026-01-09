using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class LoanService
    {
        public string BorrowBook(string title, string user)
        {
            return $"Book '{title}' has been borrowed by {user}.";
        }

        public string ReturnBook(string title, string user)
        {
            return $"Book '{title}' has been returned by {user}.";
        }
    }

}
