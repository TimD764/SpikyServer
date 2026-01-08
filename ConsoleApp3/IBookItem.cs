using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public interface IBookItem
    {
        void Add(IBookItem item);
        IBookItem Get(int index);
        bool Remove(IBookItem bookItem);
        string Display();
    }
}
