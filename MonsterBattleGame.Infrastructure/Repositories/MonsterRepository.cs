using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Infrastructure.Data;

namespace MonsterBattleGame.Infrastructure.Repositories
{
    // Repository för Monster - använder GenericRepository som bas
    public class MonsterRepository : GenericRepository<Monster>, IMonsterRepository
    {
        // Konstruktor som skickar vidare DbContext till base class
        public MonsterRepository(ApplicationDbContext context)
            : base(context)
        {
        }
    }
}