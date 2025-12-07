using Microsoft.EntityFrameworkCore;
using SecondHandTrade.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SecondHandTrade.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            // Performans notu: Eğer salt-okuma yapılacaksa AsNoTracking tercih edilebilir.
            // return await _dbSet.AsNoTracking().ToListAsync();
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            // Burada da AsNoTracking isteğe bağlı olarak kullanılabilir.
            // return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public virtual void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public virtual void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        public virtual async Task SaveAsync()
        {
            try
            {
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChangesAsync başarılı. Etkilenen kayıt: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SaveChangesAsync HATASI: {ex.Message}");
                throw;
            }
        }
    }
}
