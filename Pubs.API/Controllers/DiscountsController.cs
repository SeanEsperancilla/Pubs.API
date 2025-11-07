using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiscountsController : ControllerBase
    {
        private readonly PubsContext _context;
        public DiscountsController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Discount>>> Get() =>
            await _context.Discounts.ToListAsync();

        [HttpGet("{discountType}/{storId}")]
        public async Task<ActionResult<Discount>> Get(string discountType, string storId)
        {
            var entity = await _context.Discounts.FindAsync(discountType, storId);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Discount>> Post(Discount d)
        {
            _context.Discounts.Add(d);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { discountType = d.Discounttype, storId = d.StorId }, d);
        }

        [HttpPut("{discountType}/{storId}")]
        public async Task<IActionResult> Put(string discountType, string storId, Discount d)
        {
            if (discountType != d.Discounttype || storId != d.StorId) return BadRequest();
            _context.Entry(d).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{discountType}/{storId}")]
        public async Task<IActionResult> Delete(string discountType, string storId)
        {
            var entity = await _context.Discounts.FindAsync(discountType, storId);
            if (entity == null) return NotFound();
            _context.Discounts.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
