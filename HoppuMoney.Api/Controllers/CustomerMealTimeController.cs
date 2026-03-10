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
    public class CustomerMealTimeController : ControllerBase
    {
        private readonly ICustomerMealTimeService _service;

        public CustomerMealTimeController(ICustomerMealTimeService service)
        {
            _service = service;
        }

        // ✅ GET: api/CustomerMealTime
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerMealTimeOutput>>> Get()
        {
            var data = await _service.GetAsync();
            return Ok(data);
        }

        // ✅ GET: api/CustomerMealTime/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerMealTimeOutput>> GetById(Guid id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // ✅ POST: api/CustomerMealTime
        [HttpPost]
        public async Task<ActionResult<CustomerMealTimeOutput>> Create([FromBody] CustomerMealTimeInput input)
        {
            var created = await _service.CreateAsync(input);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        // ✅ PUT: api/CustomerMealTime/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CustomerMealTimeInput input)
        {
            var updated = await _service.UpdateAsync(id, input);

            return updated != null
                ? Ok(updated)
                : NotFound($"CustomerMealTime {id} not found.");
        }
    }
}
