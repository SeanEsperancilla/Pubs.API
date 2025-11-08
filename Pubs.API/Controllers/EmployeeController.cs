using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Dto;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly PubsContext _ctx;
        private readonly IMapper _mapper;

        public EmployeesController(PubsContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll()
        {
            var items = await _ctx.Employees.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<EmployeeDto>>(items));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> Get(int id)
        {
            var item = await _ctx.Employees.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<EmployeeDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeDto dto)
        {
            var entity = _mapper.Map<Employee>(dto);
            _ctx.Employees.Add(entity);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entity.EmpId }, _mapper.Map<EmployeeDto>(entity));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeDto dto)
        {
            if (id != dto.EmpId) return BadRequest();
            var entity = await _ctx.Employees.FindAsync(id);
            if (entity == null) return NotFound();
            _mapper.Map(dto, entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _ctx.Employees.FindAsync(id);
            if (entity == null) return NotFound();
            _ctx.Employees.Remove(entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
