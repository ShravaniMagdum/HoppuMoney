using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicineMasterController : ControllerBase
    {
        private readonly IMedicineMasterService _medicineService;

        public MedicineMasterController(IMedicineMasterService medicineService)
        {
            _medicineService = medicineService;
        }

        // GET: api/MedicineMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicineMasterOutput>>> Get()
        {
            var medicines = await _medicineService.GetAsync();
            return Ok(medicines);
        }

        // GET: api/MedicineMaster/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MedicineMasterOutput>> GetById(Guid id)
        {
            var medicine = await _medicineService.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            return Ok(medicine);
        }

        // POST: api/MedicineMaster
        [HttpPost]
        public async Task<ActionResult<MedicineMasterOutput>> Create([FromBody] MedicineMasterInput input)
        {
            var medicine = await _medicineService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, medicine);
        }

        // PUT: api/MedicineMaster/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MedicineMasterInput input)
        {
            var updatedMedicine = await _medicineService.UpdateAsync(id, input);
            return updatedMedicine != null ? Ok(updatedMedicine) : NotFound($"MedicineMaster {id} not found.");
        }
    }
}
