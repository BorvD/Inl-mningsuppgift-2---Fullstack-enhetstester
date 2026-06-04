using Microsoft.EntityFrameworkCore;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Infrastructure.Data;

namespace MonsterBattleGame.Infrastructure.Repositories
{
    // GenericRepository är en generell implementation av CRUD
    // Den fungerar för ALLA entiteter (Monster, User, Battle osv)
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        // DbContext används för att kommunicera med databasen
        protected readonly ApplicationDbContext _context;

        // DbSet representerar en tabell i databasen
        private readonly DbSet<T> _dbSet;

        // Constructor Injection (Dependency Injection)
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        // Hämtar alla rader i tabellen
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        // Hämtar en specifik rad via ID
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        // Lägger till en ny rad i databasen
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        // Uppdaterar en befintlig rad
        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        // Tar bort en rad via ID
        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}