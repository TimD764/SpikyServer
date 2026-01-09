using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class BookMetadata : IBookMetadata
    {
        public string Author { get; }
        public string Publisher { get; }

        public BookMetadata(string author, string publisher)
        {
            Author = author;
            Publisher = publisher;
        }
    }

}
