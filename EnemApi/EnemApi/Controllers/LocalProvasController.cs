using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnemApi.Data;
using EnemApi.Models;

namespace EnemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalProvasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocalProvasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/LocalProvas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LocalProva>>> GetLOCALPROVAS()
        {
            return await _context.LOCALPROVAS.ToListAsync();
        }

        // GET: api/LocalProvas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LocalProva>> GetLocalProva(int id)
        {
            var localProva = await _context.LOCALPROVAS.FindAsync(id);

            if (localProva == null)
            {
                return NotFound();
            }

            return localProva;
        }

        // PUT: api/LocalProvas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLocalProva(int id, LocalProva localProva)
        {
            if (id != localProva.Id)
            {
                return BadRequest();
            }

            _context.Entry(localProva).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LocalProvaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/LocalProvas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LocalProva>> PostLocalProva(LocalProva localProva)
        {
            _context.LOCALPROVAS.Add(localProva);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLocalProva", new { id = localProva.Id }, localProva);
        }

        // DELETE: api/LocalProvas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLocalProva(int id)
        {
            var localProva = await _context.LOCALPROVAS.FindAsync(id);
            if (localProva == null)
            {
                return NotFound();
            }

            _context.LOCALPROVAS.Remove(localProva);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LocalProvaExists(int id)
        {
            return _context.LOCALPROVAS.Any(e => e.Id == id);
        }
    }
}
