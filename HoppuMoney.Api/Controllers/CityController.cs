using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityOutput>>> Get()
        {
            var city = await _cityService.GetAsync();
            return Ok(city);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CityOutput>> GetById(Guid id)
        {
            var city = await _cityService.GetByIdAsync(id);
            if (city == null) return NotFound();
            return Ok(city);
        }

        [HttpPost]
        public async Task<ActionResult<CityOutput>> Create([FromBody] CityInput input)
        {
            var city = await _cityService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = city.Id }, city);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCity(Guid id, [FromBody] CityInput input)
        {
            var result = await _cityService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"City {id} not found.");
        }
    }
}
