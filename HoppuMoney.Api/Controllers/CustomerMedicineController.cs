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
    public class CustomerMedicineController : ControllerBase
    {
        private readonly ICustomerMedicineService _service;

        public CustomerMedicineController(ICustomerMedicineService service)
        {
            _service = service;
        }

        // GET: api/CustomerMedicine
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerMedicineOutput>>> Get()
        {
            var result = await _service.GetAsync();
            return Ok(result);
        }

        // GET: api/CustomerMedicine/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CustomerMedicineOutput>> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST: api/CustomerMedicine
        [HttpPost]
        public async Task<ActionResult<CustomerMedicineOutput>> Create(
            [FromBody] CustomerMedicineInput input)
        {
            if (input.UserId == null)
                return BadRequest("UserId is required");

            var result = await _service.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        //bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> AddBulk(CustomerMedicineBulkInput input)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddBulkAsync(input);
            return Ok(result);
        }



        // PUT: api/CustomerMedicine/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] CustomerMedicineInput input)
        {
            var result = await _service.UpdateAsync(id, input);
            if (result == null)
                return NotFound($"CustomerMedicine with Id {id} not found.");

            return Ok(result);
        }
    }
}
