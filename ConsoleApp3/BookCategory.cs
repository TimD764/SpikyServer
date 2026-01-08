using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class BookCategory : IBookItem
    {
        private List<IBookItem> _booktems = new List<IBookItem>();

        public void Add(IBookItem item)
        {
            _booktems.Add(item);
        }


        public bool Remove(IBookItem bookItem)
        {
            return _booktems.Remove(bookItem);
        }

        IBookItem IBookItem.Get(int index)
        {
            return (IBookItem) _booktems[index];
        }

        public string Display()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in _booktems)
            {
                sb.Append(item.Display() + "\r\n" );
            }

            return sb.ToString();
        }
    }
}
