using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly PubsContext _context;
        public SalesController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sale>>> Get() =>
            await _context.Sales.ToListAsync();

        [HttpGet("{storId}/{ordNum}/{titleId}")]
        public async Task<ActionResult<Sale>> Get(string storId, string ordNum, string titleId)
        {
            var entity = await _context.Sales.FindAsync(storId, ordNum, titleId);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Sale>> Post(Sale sale)
        {
            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { storId = sale.StorId, ordNum = sale.OrdNum, titleId = sale.TitleId }, sale);
        }

        [HttpPut("{storId}/{ordNum}/{titleId}")]
        public async Task<IActionResult> Put(string storId, string ordNum, string titleId, Sale sale)
        {
            if (storId != sale.StorId || ordNum != sale.OrdNum || titleId != sale.TitleId) return BadRequest();
            _context.Entry(sale).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{storId}/{ordNum}/{titleId}")]
        public async Task<IActionResult> Delete(string storId, string ordNum, string titleId)
        {
            var entity = await _context.Sales.FindAsync(storId, ordNum, titleId);
            if (entity == null) return NotFound();
            _context.Sales.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
