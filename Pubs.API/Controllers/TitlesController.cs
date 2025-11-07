using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TitlesController : ControllerBase
    {
        private readonly PubsContext _context;
        public TitlesController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Title>>> Get() =>
            await _context.Titles.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Title>> Get(string id)
        {
            var entity = await _context.Titles.FindAsync(id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Title>> Post(Title title)
        {
            _context.Titles.Add(title);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = title.TitleId }, title);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Title title)
        {
            if (id != title.TitleId) return BadRequest();
            _context.Entry(title).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _context.Titles.FindAsync(id);
            if (entity == null) return NotFound();
            _context.Titles.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
