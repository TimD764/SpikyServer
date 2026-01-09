using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Book : IBookItem
    {
        protected string _name;
        protected string _description;

        private readonly IBookMetadata _metadata;

        public Book(string name, string description, IBookMetadata metadata)
        {
            _name = name;
            _description = description;
            _metadata = metadata;
        }

        public virtual string Name
        {
            get { return _name; }
        }

        public virtual string Description 
        {
            get { return _description; }
        }

        public void Add(IBookItem item)
        {
            throw new InvalidOperationException("Can't apply this methon on a book");
        }

        public virtual string Display()
        {
            return $"{_name} {_description} - Author: {_metadata.Author} Publisher ({_metadata.Publisher})";
        }

        public IBookItem Get(int index)
        {
            throw new InvalidOperationException("Can't apply this methon on a book");
          
        }

        public bool Remove(IBookItem bookItem)
        {
            throw new InvalidOperationException("Can't apply this methon on a book");
        }
    }
}
