using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineIntakeLogController : ControllerBase
    {
        private readonly IMedicineIntakeLogService _service;

        public MedicineIntakeLogController(IMedicineIntakeLogService service)
        {
            _service = service;
        }

        // GET: api/MedicineIntakeLog
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicineIntakeLogOutput>>> Get()
        {
            var result = await _service.GetAsync();
            return Ok(result);
        }

        // GET: api/MedicineIntakeLog/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MedicineIntakeLogOutput>> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST: api/MedicineIntakeLog
        [HttpPost]
        public async Task<ActionResult<MedicineIntakeLogOutput>> Create(
            [FromBody] MedicineIntakeLogInput input)
        {
            var result = await _service.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT: api/MedicineIntakeLog/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] MedicineIntakeLogInput input)
        {
            var result = await _service.UpdateAsync(id, input);
            if (result == null)
                return NotFound($"MedicineIntakeLog with Id {id} not found.");

            return Ok(result);
        }
    }
}
