using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KanbanApi.Data;
using KanbanApi.Models;

namespace KanbanApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoardsController : ControllerBase
    {
        private readonly KanbanDbContext _context;
        private readonly RedisCacheService _cache;

        public BoardsController(KanbanDbContext context, RedisCacheService cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Board>> GetBoard(int id)
        {
            string cacheKey = $"board_{id}";

            
            var cachedBoard = await _cache.GetAsync<Board>(cacheKey);
            if (cachedBoard != null)
            {
                return Ok(cachedBoard);
            }

            
            var board = await _context.Boards
                .Include(b => b.Lists!)
                .ThenInclude(l => l.Cards)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (board == null) return NotFound();

            
            await _cache.SetAsync(cacheKey, board, TimeSpan.FromSeconds(60));

            return Ok(board);
        }

        
        [HttpGet("metrics")]
        public IActionResult GetCacheMetrics()
        {
            return Ok(_cache.GetMetrics());
        }

        
        [HttpPost]
        public async Task<ActionResult<Board>> CreateBoard(Board board)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Boards.Add(board);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBoard), new { id = board.Id }, board);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBoard(int id, Board updatedBoard)
        {
            if (id != updatedBoard.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Entry(updatedBoard).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                
                await _cache.RemoveAsync($"board_{id}");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Boards.Any(e => e.Id == id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBoard(int id)
        {
            var board = await _context.Boards.FindAsync(id);
            if (board == null) return NotFound();

            _context.Boards.Remove(board);
            await _context.SaveChangesAsync();

            
            await _cache.RemoveAsync($"board_{id}");

            return NoContent();
        }
    }
}