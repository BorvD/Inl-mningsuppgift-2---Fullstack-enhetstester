using Microsoft.AspNetCore.Mvc;
using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Interfaces;
using MonsterBattleGame.Domain.Enums;

namespace MonsterBattleGame.API.Controllers
{
    // API för battles
    [ApiController]
    [Route("api/[controller]")]
    public class BattleController : ControllerBase
    {
        private readonly IBattleService _battleService;

        public BattleController(IBattleService battleService)
        {
            _battleService = battleService;
        }

        [HttpPost("start")]
        public async Task<ActionResult<BattleDto>> StartBattle(int userId, string playerMonster)
        {
            // konverterar string → enum i backend (rätt plats för detta)
            var monsterEnum = Enum.Parse<MonsterType>(playerMonster, ignoreCase: true);

            var result = await _battleService.StartBattleAsync(userId, monsterEnum);

            return Ok(result);
        }

        // GET: api/battle/history?userId=1
        [HttpGet("history")]
        public async Task<ActionResult<List<BattleDto>>> GetHistory(int userId)
        {
            var result = await _battleService.GetBattleHistoryAsync(userId);
            return Ok(result);
        }
    }
}