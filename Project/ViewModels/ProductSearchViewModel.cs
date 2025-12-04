using SecondHandTrade.Models;
using System.Collections.Generic;

namespace SecondHandTrade.ViewModels
{
    public class ProductSearchViewModel
    {
        public string SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public IEnumerable<Product> Products { get; set; }
        public IEnumerable<Category> Categories { get; set; }
    }
}