using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class BookMetadataFactory
    {
        private readonly Dictionary<string, IBookMetadata> _cache
            = new Dictionary<string, IBookMetadata>();

        public IBookMetadata GetMetadata(string author, string publisher)
        {
            string key = $"{author}_{publisher}";

            if (!_cache.ContainsKey(key))
            {
                _cache[key] = new BookMetadata(author, publisher);
            }

            return _cache[key];
        }
    }

}
