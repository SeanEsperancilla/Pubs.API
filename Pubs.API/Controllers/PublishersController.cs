using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublishersController : ControllerBase
    {
        private readonly PubsContext _context;
        public PublishersController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Publisher>>> Get() =>
            await _context.Publishers.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Publisher>> Get(string id)
        {
            var entity = await _context.Publishers.FindAsync(id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Publisher>> Post(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = publisher.PubId }, publisher);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Publisher publisher)
        {
            if (id != publisher.PubId) return BadRequest();
            _context.Entry(publisher).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _context.Publishers.FindAsync(id);
            if (entity == null) return NotFound();
            _context.Publishers.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
