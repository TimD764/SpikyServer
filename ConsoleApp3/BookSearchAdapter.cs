using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class BookSearchAdapter : IBookSearch
    {
        private readonly BookCategory _catalog;
        private readonly LegacySearchService _searchService;

        public BookSearchAdapter(BookCategory catalog)
        {
            _catalog = catalog;
            _searchService = new LegacySearchService();
        }

        public string Search(string keyword)
        {
            string catalogText = _catalog.Display();
            return _searchService.SearchFromText(catalogText, keyword);
        }
    }

}
