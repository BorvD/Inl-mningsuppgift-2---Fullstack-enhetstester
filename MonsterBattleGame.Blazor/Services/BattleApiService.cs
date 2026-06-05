using System.Net.Http.Json;
using MonsterBattleGame.Blazor.Models;

namespace MonsterBattleGame.Blazor.Services
{
    // Service som pratar med Battle API
    public class BattleApiService
    {
        private readonly HttpClient _http;

        public BattleApiService(HttpClient http)
        {
            _http = http;
        }

        // Startar en battle
        public async Task<BattleDto?> StartBattleAsync(int userId, string playerMonster)
        {
            // Skickar userId + monster (som string) till API
            var response = await _http.PostAsync(
                $"api/Battle/start?userId={userId}&playerMonster={playerMonster}",
                null);

            //  VIKTIGT: om API:t failar, se felet
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine("STATUS: " + response.StatusCode);
                Console.WriteLine("BODY: " + error);
                return null;
            }

            // Konverterar svaret från API till BattleDto
            return await response.Content.ReadFromJsonAsync<BattleDto>();
        }

        // Hämtar battle historik
        public async Task<List<BattleDto>> GetHistoryAsync(int userId)
        {
            var result = await _http.GetFromJsonAsync<List<BattleDto>>(
                $"api/Battle/history?userId={userId}");

            return result ?? new List<BattleDto>();
        }
    }
}