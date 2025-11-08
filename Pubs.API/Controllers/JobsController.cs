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
    public class JobsController : ControllerBase
    {
        private readonly PubsContext _ctx;
        private readonly IMapper _mapper;

        public JobsController(PubsContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobDto>>> GetAll()
        {
            var items = await _ctx.Jobs.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<JobDto>>(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobDto>> Get(string id)
        {
            var item = await _ctx.Jobs.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<JobDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult<JobDto>> Create([FromBody] JobDto dto)
        {
            var entity = _mapper.Map<Job>(dto);
            _ctx.Jobs.Add(entity);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entity.JobId }, _mapper.Map<JobDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] JobDto dto)
        {
            if (id != dto.JobId) return BadRequest();
            var entity = await _ctx.Jobs.FindAsync(id);
            if (entity == null) return NotFound();
            _mapper.Map(dto, entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _ctx.Jobs.FindAsync(id);
            if (entity == null) return NotFound();
            _ctx.Jobs.Remove(entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
