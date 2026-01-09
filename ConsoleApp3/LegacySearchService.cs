using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class LegacySearchService
    {
        public string SearchFromText(string catalogText, string keyword)
        {
            var lines = catalogText.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries);

            var result = lines
                .Where(line => line.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            return string.Join(Environment.NewLine, result);
        }
    }

}
