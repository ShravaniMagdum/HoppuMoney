using HoppuMoney.Domain.Services;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictController : ControllerBase
    {
        private readonly IDistrictService _districtService;

        public DistrictController(IDistrictService districtService)
        {
            _districtService = districtService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistrictOutput>>> Get()
        {
            var district = await _districtService.GetAsync();
            return Ok(district);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DistrictOutput>> GetById(Guid id)
        {
            var district = await _districtService.GetByIdAsync(id);
            if (district == null) return NotFound();
            return Ok(district);
        }

        [HttpPost]
        public async Task<ActionResult<DistrictOutput>> Create([FromBody] DistrictInput input)
        {
            var district = await _districtService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = district.Id }, district);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDistrict(Guid id, [FromBody] DistrictInput input)
        {
            var result = await _districtService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"District {id} not found.");
        }
    }
}
