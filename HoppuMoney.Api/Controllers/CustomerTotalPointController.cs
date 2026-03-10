using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerTotalPointController : ControllerBase
    {
        private readonly ICustomerTotalPointService _customerTotalPointService;

        public CustomerTotalPointController(ICustomerTotalPointService customerTotalPointService)
        {
            _customerTotalPointService = customerTotalPointService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerTotalPointOutput>>> Get()
        {
            var points = await _customerTotalPointService.GetAsync();
            return Ok(points);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerTotalPointOutput>> GetById(Guid id)
        {
            var point = await _customerTotalPointService.GetByIdAsync(id);
            if (point == null) return NotFound();
            return Ok(point);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerTotalPointOutput>> Create([FromBody] CustomerTotalPointInput input)
        {
            var point = await _customerTotalPointService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = point.Id }, point);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CustomerTotalPointInput input)
        {
            var result = await _customerTotalPointService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"CustomerTotalPoint {id} not found.");
        }

    }
}
