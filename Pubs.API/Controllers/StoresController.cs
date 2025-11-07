using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly PubsContext _context;
        public StoresController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Store>>> Get() =>
            await _context.Stores.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Store>> Get(string id)
        {
            var entity = await _context.Stores.FindAsync(id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Store>> Post(Store store)
        {
            _context.Stores.Add(store);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = store.StorId }, store);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Store store)
        {
            if (id != store.StorId) return BadRequest();
            _context.Entry(store).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _context.Stores.FindAsync(id);
            if (entity == null) return NotFound();
            _context.Stores.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
