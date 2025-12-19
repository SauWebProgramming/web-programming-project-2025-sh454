using Microsoft.EntityFrameworkCore;
using SecondHandTrade.Data;
using SecondHandTrade.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecondHandTrade.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }
        // Özgün Repositories
        public async Task<IEnumerable<Product>> GetProductsWithCategoryAndUserAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.User)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<Product> GetProductWithCategoryAndUserAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetProductsByUserIdAsync(string userId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetActiveProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm, int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.User)
                .Where(p => p.IsActive);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.Title.Contains(searchTerm) || p.Description.Contains(searchTerm));
            }

            if (categoryId.HasValue && categoryId > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            return await query.OrderByDescending(p => p.CreatedDate).ToListAsync();
        }
    }
}
