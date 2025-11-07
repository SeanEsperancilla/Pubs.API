using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TitleAuthorController : ControllerBase
    {
        private readonly PubsContext _context;
        public TitleAuthorController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Titleauthor>>> Get() =>
            await _context.Titleauthors.ToListAsync();

        [HttpGet("{auId}/{titleId}")]
        public async Task<ActionResult<Titleauthor>> Get(string auId, string titleId)
        {
            var entity = await _context.Titleauthors.FindAsync(auId, titleId);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Titleauthor>> Post(Titleauthor ta)
        {
            _context.Titleauthors.Add(ta);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { auId = ta.AuId, titleId = ta.TitleId }, ta);
        }

        [HttpPut("{auId}/{titleId}")]
        public async Task<IActionResult> Put(string auId, string titleId, Titleauthor ta)
        {
            if (auId != ta.AuId || titleId != ta.TitleId) return BadRequest();
            _context.Entry(ta).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{auId}/{titleId}")]
        public async Task<IActionResult> Delete(string auId, string titleId)
        {
            var entity = await _context.Titleauthors.FindAsync(auId, titleId);
            if (entity == null) return NotFound();
            _context.Titleauthors.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
