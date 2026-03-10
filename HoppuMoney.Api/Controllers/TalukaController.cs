using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TalukaController : ControllerBase
    {
        private readonly ITalukaService _talukaService;

        public TalukaController(ITalukaService talukaService)
        {
            _talukaService = talukaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TalukaOutput>>> Get()
        {
            var taluka = await _talukaService.GetAsync();
            return Ok(taluka);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TalukaOutput>> GetById(Guid id)
        {
            var taluka = await _talukaService.GetByIdAsync(id);
            if (taluka == null) return NotFound();
            return Ok(taluka);
        }

        [HttpPost]
        public async Task<ActionResult<TalukaOutput>> Create([FromBody] TalukaInput input)
        {
            var taluka = await _talukaService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = taluka.Id }, taluka);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TalukaOutput>> Update(Guid id, [FromBody] TalukaInput input)
        {
            var updatedTaluka = await _talukaService.UpdateAsync(id, input);
            if (updatedTaluka == null)
                return NotFound();

            return Ok(updatedTaluka);
        }

    }
}
