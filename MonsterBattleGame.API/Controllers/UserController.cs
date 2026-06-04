using Microsoft.AspNetCore.Mvc;
using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Interfaces;

namespace MonsterBattleGame.API.Controllers
{
    // Säger att detta är en API-controller
    // Alla endpoints börjar med: /api/user
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // Service från Application-lagret
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/user
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            return Ok(await _userService.GetAllAsync());
        }

        // GET: api/user/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // POST: api/user
        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(UserDto dto)
        {
            var created = await _userService.CreateAsync(dto);
            return Ok(created);
        }

        // PUT: api/user
        [HttpPut]
        public async Task<IActionResult> Update(UserDto dto)
        {
            var result = await _userService.UpdateAsync(dto);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/user/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}