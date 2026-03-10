using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopBillingController : ControllerBase
    {
        private readonly IShopBillingService _shopBillingService;

        public ShopBillingController(IShopBillingService shopBillingService)
        {
            _shopBillingService = shopBillingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopBillingOutput>>> Get()
        {
            var shopBilling = await _shopBillingService.GetAsync();
            return Ok(shopBilling);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopBillingOutput>> GetById(Guid id)
        {
            var shopBilling = await _shopBillingService.GetByIdAsync(id);
            if (shopBilling == null) return NotFound();
            return Ok(shopBilling);
        }

        [HttpPost]
        public async Task<ActionResult<ShopBillingOutput>> Create([FromBody] ShopBillingInput input)
        {
            var shopBilling = await _shopBillingService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = shopBilling.Id }, shopBilling);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShopBilling(Guid id, [FromBody] ShopBillingInput input)
        {
            var result = await _shopBillingService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"ShopBilling {id} not found.");
        }
    }
}
