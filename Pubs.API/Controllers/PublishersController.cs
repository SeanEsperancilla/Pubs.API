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
    public class PublishersController : ControllerBase
    {
        private readonly PubsContext _ctx;
        private readonly IMapper _mapper;

        public PublishersController(PubsContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PublisherDto>>> GetAll()
        {
            var items = await _ctx.Publishers.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<PublisherDto>>(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PublisherDto>> Get(string id)
        {
            var item = await _ctx.Publishers.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<PublisherDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult<PublisherDto>> Create([FromBody] PublisherDto dto)
        {
            var entity = _mapper.Map<Publisher>(dto);
            _ctx.Publishers.Add(entity);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entity.PubId }, _mapper.Map<PublisherDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] PublisherDto dto)
        {
            if (id != dto.PubId) return BadRequest();
            var entity = await _ctx.Publishers.FindAsync(id);
            if (entity == null) return NotFound();
            _mapper.Map(dto, entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _ctx.Publishers.FindAsync(id);
            if (entity == null) return NotFound();
            _ctx.Publishers.Remove(entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
