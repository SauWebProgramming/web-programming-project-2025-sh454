using SecondHandTrade.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SecondHandTrade.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsWithCategoryAndUserAsync();
        Task<Product> GetProductWithCategoryAndUserAsync(int id);
        Task<IEnumerable<Product>> GetProductsByUserIdAsync(string userId);
        Task<IEnumerable<Product>> GetActiveProductsAsync();
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm, int? categoryId);
    }
}