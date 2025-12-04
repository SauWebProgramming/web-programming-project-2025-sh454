using Microsoft.EntityFrameworkCore;
using SecondHandTrade.Data;
using SecondHandTrade.Models;
using System.Threading.Tasks;

namespace SecondHandTrade.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> CategoryExistsAsync(string name)
        {
            return await _context.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower());
        }
    }
}