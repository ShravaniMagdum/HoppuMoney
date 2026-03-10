using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerBillingController : ControllerBase
    {
        private readonly ICustomerBillingService _customerBillingService;

        public CustomerBillingController(ICustomerBillingService customerBillingService)
        {
            _customerBillingService = customerBillingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerBillingOutput>>> Get()
        {
            var customerBilling = await _customerBillingService.GetAsync();
            return Ok(customerBilling);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerBillingOutput>> GetById(Guid id)
        {
            var customerBilling = await _customerBillingService.GetByIdAsync(id);
            if (customerBilling == null) return NotFound();
            return Ok(customerBilling);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerBillingOutput>> Create([FromBody] CustomerBillingInput input)
        {
            var customerBilling = await _customerBillingService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = customerBilling.Id }, customerBilling);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CustomerBillingInput input)
        {
            var result = await _customerBillingService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"CustomerBilling {id} not found.");
        }
    }
}
