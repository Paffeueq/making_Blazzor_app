using BlogShared.Models;
using BlogServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly IGameService _service;

        public GameController(IGameService service)
        {
            _service = service;
        }

        // GET: /api/game
        [HttpGet]
        public async Task<ActionResult<List<VideoGame>>> Get()
        {
            return Ok(await _service.GetAllAsync());
        }

        // GET: /api/game/1
        [HttpGet("{id}")]
        public async Task<ActionResult<VideoGame>> Get(int id)
        {
            var game = await _service.GetByIdAsync(id);
            if (game == null) return NotFound();
            return Ok(game);
        }

        // POST: /api/game
        [HttpPost]
        public async Task<ActionResult<VideoGame>> Post(VideoGame game)
        {
            var created = await _service.AddAsync(game);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT: /api/game/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, VideoGame game)
        {
            if (id != game.Id) return BadRequest();
            var updated = await _service.UpdateAsync(game);
            if (!updated) return NotFound();
            return NoContent();
        }

        // DELETE: /api/game/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
