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
    public class CustomerReminderSettingsController : ControllerBase
    {
        private readonly ICustomerReminderSettingsService _service;

        public CustomerReminderSettingsController(ICustomerReminderSettingsService service)
        {
            _service = service;
        }

        // GET: api/CustomerReminderSettings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerReminderSettingsOutput>>> GetAll()
        {
            var result = await _service.GetAsync();
            return Ok(result);
        }

        // GET: api/CustomerReminderSettings/{userId}
        [HttpGet("{Id:guid}")]
        public async Task<ActionResult<CustomerReminderSettingsOutput>> GetById(Guid Id)
        {
            var result = await _service.GetByIdAsync(Id);
            if (result == null)
                return NotFound($"Settings for Customer {Id} not found.");

            return Ok(result);
        }

        // POST: api/CustomerReminderSettings
        [HttpPost]
        public async Task<ActionResult<CustomerReminderSettingsOutput>> Create(
            [FromBody] CustomerReminderSettingsInput input)
        {
            var result = await _service.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { Id = result.Id }, result);
        }

        // PUT: api/CustomerReminderSettings/{Id}
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Update(
            Guid Id,
            [FromBody] CustomerReminderSettingsInput input)
        {
            var result = await _service.UpdateAsync(Id, input);
            if (result == null)
                return NotFound($"Settings for Customer {Id} not found.");

            return Ok(result);
        }
    }
}
