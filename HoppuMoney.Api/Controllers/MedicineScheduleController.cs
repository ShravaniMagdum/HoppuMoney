using Microsoft.AspNetCore.Mvc;
using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;

namespace HoppuMoney.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineScheduleController : ControllerBase
    {
        private readonly IMedicineScheduleService _service;

        public MedicineScheduleController(IMedicineScheduleService service)
        {
            _service = service;
        }

        // GET: api/MedicineSchedule
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAsync();
            return Ok(result);
        }

        // GET: api/MedicineSchedule/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST: api/MedicineSchedule
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicineScheduleInput input)
        {
            var result = await _service.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MedicineScheduleInput input)
        {
            var updated = await _service.UpdateAsync(id, input);
            if (updated == null)
                return NotFound();

            return Ok(updated); // or NoContent() if you prefer
        }



    }
}
