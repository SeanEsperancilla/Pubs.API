using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly PubsContext _context;
        public JobsController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Job>>> Get() =>
            await _context.Jobs.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Job>> Get(short id)
        {
            var entity = await _context.Jobs.FindAsync(id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Job>> Post(Job job)
        {
            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = job.JobId }, job);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(short id, Job job)
        {
            if (id != job.JobId) return BadRequest();
            _context.Entry(job).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            var entity = await _context.Jobs.FindAsync(id);
            if (entity == null) return NotFound();
            _context.Jobs.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
