using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Infrastructure.Data;

namespace MonsterBattleGame.Infrastructure.Repositories
{
    // BattleRepository hanterar databasoperationer för Battle
    // Ärver all CRUD-logik från GenericRepository
    public class BattleRepository : GenericRepository<Battle>, IBattleRepository
    {
        // Skickar vidare DbContext till basklassen
        public BattleRepository(ApplicationDbContext context)
            : base(context)
        {
        }
    }
}