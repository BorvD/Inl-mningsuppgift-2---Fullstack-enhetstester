using System.Net.Http.Json;
using MonsterBattleGame.Blazor.Models;

namespace MonsterBattleGame.Blazor.Services
{
    // Service som pratar med backend API
    public class UserApiService
    {
        private readonly HttpClient _http;

        // Dependency Injection
        public UserApiService(HttpClient http)
        {
            _http = http;
        }

        // Hämtar alla users från API
        public async Task<List<UserDto>> GetUsersAsync()
        {
            return await _http.GetFromJsonAsync<List<UserDto>>("api/User")
                   ?? new List<UserDto>();
        }

        // Skapar en ny user
        public async Task CreateUserAsync(UserDto user)
        {
            await _http.PostAsJsonAsync("api/User", user);
        }

        // Uppdaterar en user
        public async Task UpdateUserAsync(UserDto user)
        {
            await _http.PutAsJsonAsync("api/User", user);
        }

        // Tar bort en user
        public async Task DeleteUserAsync(int id)
        {
            await _http.DeleteAsync($"api/User/{id}");
        }
    }
}