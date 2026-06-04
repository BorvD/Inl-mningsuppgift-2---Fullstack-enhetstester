using Microsoft.EntityFrameworkCore;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Infrastructure.Data;

namespace MonsterBattleGame.Infrastructure.Repositories
{
    // UserRepository hanterar databasoperationer för User
    // Ärver all CRUD-logik från GenericRepository
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        // Skickar vidare DbContext till basklassen
        public UserRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }
    }

}