using SecondHandTrade.Models;
using System.Threading.Tasks;

namespace SecondHandTrade.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<bool> CategoryExistsAsync(string name);
    }
}