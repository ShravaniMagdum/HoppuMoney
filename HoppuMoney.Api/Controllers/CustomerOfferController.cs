using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerOfferController : ControllerBase
    {
        private readonly ICustomerOfferService _customerOfferService;

        public CustomerOfferController(ICustomerOfferService customerOfferService)
        {
            _customerOfferService = customerOfferService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerOfferOutput>>> Get()
        {
            var offer = await _customerOfferService.GetAsync();
            return Ok(offer);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerOfferOutput>> GetById(Guid id)
        {
            var offer = await _customerOfferService.GetByIdAsync(id);
            if (offer == null) return NotFound();
            return Ok(offer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerOfferOutput>> Create([FromBody] CustomerOfferInput input)
        {
            var offer = await _customerOfferService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomerOffer(Guid id, [FromBody] CustomerOfferInput input)
        {
            var result = await _customerOfferService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"CustomerOffer {id} not found.");
        }
    }
}
