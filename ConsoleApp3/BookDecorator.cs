using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class BookDecorator : Book
    {
        protected Book _book;
        public BookDecorator(Book book, string name, string description, IBookMetadata metadata ) : base(name, description, metadata)
        {
            _book = book;
            _name = base._name;
            _description = base._description;

        }

        public override string Name
        {
            get
            {
                return $"{_book.Name}, {_name}";
            }
        }

        public override string Description
        {
            get
            {
                return $"{_book.Description}, {_description}";
            }
        }

        public override string Display()
        {
            return $"{_book.Name} : {_name} , {_book.Description} : {_description}";
        }
    }
}
