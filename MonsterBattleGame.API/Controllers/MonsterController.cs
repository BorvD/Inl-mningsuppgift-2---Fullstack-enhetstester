using Microsoft.AspNetCore.Mvc;
using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Interfaces;

namespace MonsterBattleGame.API.Controllers
{
    // Säger att detta är en API-controller
    // Alla endpoints börjar med: /api/monster
    [ApiController]
    [Route("api/[controller]")]
    public class MonsterController : ControllerBase
    {
        // Service från Application-lagret (business logic)
        private readonly IMonsterService _monsterService;

        // Dependency Injection via constructor
        public MonsterController(IMonsterService monsterService)
        {
            _monsterService = monsterService;
        }

        // GET: api/monster
        // Hämtar alla monsters från systemet
        [HttpGet]
        public async Task<ActionResult<List<MonsterDto>>> GetAll()
        {
            var monsters = await _monsterService.GetAllAsync();

            return Ok(monsters);
        }

        // GET: api/monster/{id}
        // Hämtar ett specifikt monster
        [HttpGet("{id}")]
        public async Task<ActionResult<MonsterDto>> GetById(int id)
        {
            var monster = await _monsterService.GetByIdAsync(id);

            if (monster == null)
                return NotFound($"Monster med id {id} hittades inte");

            return Ok(monster);
        }

        // POST: api/monster
        // Skapar ett nytt monster
        [HttpPost]
        public async Task<ActionResult<MonsterDto>> Create(MonsterDto dto)
        {
            var created = await _monsterService.CreateAsync(dto);

            return Ok(created);
        }

        // PUT: api/monster
        // Uppdaterar ett monster
        [HttpPut]
        public async Task<IActionResult> Update(MonsterDto dto)
        {
            var result = await _monsterService.UpdateAsync(dto);

            if (!result)
                return NotFound("Monster hittades inte");

            return NoContent();
        }

        // DELETE: api/monster/{id}
        // Tar bort ett monster
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _monsterService.DeleteAsync(id);

            if (!result)
                return NotFound("Monster hittades inte");

            return NoContent();
        }
    }
}