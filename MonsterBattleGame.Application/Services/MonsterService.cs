using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Interfaces;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Interfaces;

namespace MonsterBattleGame.Application.Services
{
    // MonsterService innehåller all logik för Monster CRUD
    // Den pratar med repository-lagret för att nå databasen
    public class MonsterService : IMonsterService
    {
        // Repository används för att komma åt databasen
        private readonly IMonsterRepository _monsterRepository;

        // Constructor Injection (Dependency Injection)
        // Här skickas repository in automatiskt via Program.cs senare
        public MonsterService(IMonsterRepository monsterRepository)
        {
            _monsterRepository = monsterRepository;
        }

        // Hämtar alla monsters från databasen
        public async Task<List<MonsterDto>> GetAllAsync()
        {
            // Hämtar alla entities från repository
            var monsters = await _monsterRepository.GetAllAsync();

            // Konverterar Domain Entities → DTOs
            return monsters.Select(m => new MonsterDto
            {
                Id = m.Id,
                Name = m.Name,
                Type = m.Type,
                CurrentHealth = m.CurrentHealth,
                MaxHealth = m.MaxHealth,
                AttackPower = m.AttackPower
            }).ToList();


        }

        // Hämtar ett monster via ID
        public async Task<MonsterDto?> GetByIdAsync(int id)
        {
            // Försöker hitta monster i databasen
            var monster = await _monsterRepository.GetByIdAsync(id);

            // Om inget monster hittas returnera null
            if (monster == null)
                return null;

            // Mappar Entity → DTO
            return new MonsterDto
            {
                Id = monster.Id,
                Name = monster.Name,
                Type = monster.Type,
                CurrentHealth = monster.CurrentHealth,
                MaxHealth = monster.MaxHealth,
                AttackPower = monster.AttackPower
            };
        }

        // Skapar nytt monster
        public async Task<MonsterDto> CreateAsync(MonsterDto dto)
        {
            // DTO → Entity (för att spara i databasen)
            var entity = new Monster
            {
                Name = dto.Name,
                Type = dto.Type,
                CurrentHealth = dto.CurrentHealth,
                MaxHealth = dto.MaxHealth,
                AttackPower = dto.AttackPower
            };

            // Sparar i databasen via repository
            await _monsterRepository.AddAsync(entity);

            // EF Core sätter ID efter save, så vi uppdaterar DTO
            dto.Id = entity.Id;

            return dto;
        }

        // Uppdaterar befintligt monster
        public async Task<bool> UpdateAsync(MonsterDto dto)
        {
            // Hämta existerande monster
            var monster = await _monsterRepository.GetByIdAsync(dto.Id);

            // Om monster inte finns → misslyckas
            if (monster == null)
                return false;

            // Uppdaterar värden
            monster.Name = dto.Name;
            monster.Type = dto.Type;
            monster.CurrentHealth = dto.CurrentHealth;
            monster.MaxHealth = dto.MaxHealth;
            monster.AttackPower = dto.AttackPower;

            // Spara ändringar i databasen
            await _monsterRepository.UpdateAsync(monster);

            return true;
        }

        // Tar bort monster
        public async Task<bool> DeleteAsync(int id)
        {
            // Tar bort via repository
            await _monsterRepository.DeleteAsync(id);

            return true;
        }
    }
}