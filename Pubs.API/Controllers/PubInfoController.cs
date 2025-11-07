using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PubInfoController : ControllerBase
    {
        private readonly PubsContext _context;
        public PubInfoController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PubInfo>>> GetAll() =>
            await _context.PubInfos.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<PubInfo>> Get(string id)
        {
            var entity = await _context.PubInfos
                .AsNoTracking()
                .SingleOrDefaultAsync(p => p.PubId == id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<PubInfo>> Post(PubInfo model)
        {
            _context.PubInfos.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.PubId }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, PubInfo model)
        {
            if (id != model.PubId) return BadRequest();
            if (!await _context.PubInfos.AnyAsync(p => p.PubId == id)) return NotFound();
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _context.PubInfos.SingleOrDefaultAsync(p => p.PubId == id);
            if (entity == null) return NotFound();
            _context.PubInfos.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}