using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly PubsContext _context;
        public AuthorsController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> Get() =>
            await _context.Authors.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Author>> Get(string id)
        {
            var entity = await _context.Authors.FindAsync(id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Author>> Post(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = author.AuId }, author);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Author author)
        {
            if (id != author.AuId) return BadRequest();
            _context.Entry(author).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _context.Authors.FindAsync(id);
            if (entity == null) return NotFound();
            _context.Authors.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
