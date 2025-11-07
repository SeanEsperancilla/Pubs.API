using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly PubsContext _context;
        public EmployeeController(PubsContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAll() =>
            await _context.Employees.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> Get(string id)
        {
            var entity = await _context.Employees
                .AsNoTracking()
                .SingleOrDefaultAsync(e => e.EmpId == id);
            return entity == null ? NotFound() : entity;
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Post(Employee model)
        {
            _context.Employees.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.EmpId }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Employee model)
        {
            if (id != model.EmpId) return BadRequest();
            if (!await _context.Employees.AnyAsync(e => e.EmpId == id)) return NotFound();
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _context.Employees.SingleOrDefaultAsync(e => e.EmpId == id);
            if (entity == null) return NotFound();
            _context.Employees.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
