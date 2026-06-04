using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Interfaces;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Interfaces;

namespace MonsterBattleGame.Application.Services
{
    // UserService innehåller all logik för User CRUD
    public class UserService : IUserService
    {
        // Repository används för att komma åt databasen
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Hämtar alla users
        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();

            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username
            }).ToList();
        }

        // Hämtar user via ID
        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username
            };
        }

        // Skapar ny user
        public async Task<UserDto> CreateAsync(UserDto dto)
        {
            var entity = new User
            {
                Username = dto.Username
            };

            await _userRepository.AddAsync(entity);

            dto.Id = entity.Id;

            return dto;
        }

        // Uppdaterar user
        public async Task<bool> UpdateAsync(UserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.Id);

            if (user == null)
                return false;

            user.Username = dto.Username;

            await _userRepository.UpdateAsync(user);

            return true;
        }

        // Tar bort user
        public async Task<bool> DeleteAsync(int id)
        {
            var exists = await _userRepository.ExistsAsync(id);

            if (!exists)
                return false;

            await _userRepository.DeleteAsync(id);
            return true;
        }
    }
}