using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerDetailController : ControllerBase
    {
        private readonly ICustomerDetailService _customerDetailService;

        public CustomerDetailController(ICustomerDetailService customerDetailService)
        {
            _customerDetailService = customerDetailService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDetailOutput>>> Get()
        {
            var customer = await _customerDetailService.GetAsync();
            return Ok(customer);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDetailOutput>> GetById(Guid id)
        {
            var customer = await _customerDetailService.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDetailOutput>> Create([FromBody] CustomerDetailInput input)
        {
            var customer = await _customerDetailService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CustomerDetailInput input)
        {
            var result = await _customerDetailService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"CustomerDetails {id} not found.");
        }
    }
}
