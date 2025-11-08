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
    public class TitlesController : ControllerBase
    {
        private readonly PubsContext _ctx;
        private readonly IMapper _mapper;

        public TitlesController(PubsContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TitleDto>>> GetAll()
        {
            var items = await _ctx.Titles.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<TitleDto>>(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TitleDto>> Get(string id)
        {
            var item = await _ctx.Titles.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<TitleDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult<TitleDto>> Create([FromBody] TitleDto dto)
        {
            var entity = _mapper.Map<Title>(dto);
            _ctx.Titles.Add(entity);
            await _ctx.SaveChangesAsync();
            var result = _mapper.Map<TitleDto>(entity);
            return CreatedAtAction(nameof(Get), new { id = entity.TitleId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] TitleDto dto)
        {
            if (id != dto.TitleId) return BadRequest();
            var entity = await _ctx.Titles.FindAsync(id);
            if (entity == null) return NotFound();
            _mapper.Map(dto, entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _ctx.Titles.FindAsync(id);
            if (entity == null) return NotFound();
            _ctx.Titles.Remove(entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
