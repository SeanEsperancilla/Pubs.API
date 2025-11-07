using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoyschedController : ControllerBase
    {
        private readonly PubsContext _context;
        public RoyschedController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Roysched>>> GetAll() =>
            await _context.Royscheds.ToListAsync();

        [HttpGet("{titleId}")]
        public async Task<ActionResult<Roysched>> Get(string titleId)
        {
            var entity = await _context.Royscheds
                .AsNoTracking()
                .SingleOrDefaultAsync(r => r.TitleId == titleId);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Roysched>> Post(Roysched model)
        {
            _context.Royscheds.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { titleId = model.TitleId }, model);
        }

        [HttpPut("{titleId}")]
        public async Task<IActionResult> Put(string titleId, Roysched model)
        {
            if (titleId != model.TitleId) return BadRequest();
            if (!await _context.Royscheds.AnyAsync(r => r.TitleId == titleId)) return NotFound();
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{titleId}")]
        public async Task<IActionResult> Delete(string titleId)
        {
            var entity = await _context.Royscheds.SingleOrDefaultAsync(r => r.TitleId == titleId);
            if (entity == null) return NotFound();
            _context.Royscheds.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
