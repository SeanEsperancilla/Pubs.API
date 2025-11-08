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
    public class StoresController : ControllerBase
    {
        private readonly PubsContext _ctx;
        private readonly IMapper _mapper;

        public StoresController(PubsContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StoreDto>>> GetAll()
        {
            var items = await _ctx.Stores.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<StoreDto>>(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StoreDto>> Get(string id)
        {
            var item = await _ctx.Stores.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<StoreDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult<StoreDto>> Create([FromBody] StoreDto dto)
        {
            var entity = _mapper.Map<Store>(dto);
            _ctx.Stores.Add(entity);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entity.StorId }, _mapper.Map<StoreDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] StoreDto dto)
        {
            if (id != dto.StorId) return BadRequest();
            var entity = await _ctx.Stores.FindAsync(id);
            if (entity == null) return NotFound();
            _mapper.Map(dto, entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _ctx.Stores.FindAsync(id);
            if (entity == null) return NotFound();
            _ctx.Stores.Remove(entity);
            await _ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
