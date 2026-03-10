using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopAccountController : ControllerBase
    {
        private readonly IShopAccountService _shopAccountService;

        public ShopAccountController(IShopAccountService shopAccountService)
        {
            _shopAccountService = shopAccountService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopAccountOutput>>> Get()
        {
            var shopAcc = await _shopAccountService.GetAsync();
            return Ok(shopAcc);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopAccountOutput>> GetById(Guid id)
        {
            var shopAcc = await _shopAccountService.GetByIdAsync(id);
            if (shopAcc == null) return NotFound();
            return Ok(shopAcc);
        }

        [HttpPost]
        public async Task<ActionResult<ShopAccountOutput>> Create([FromBody] ShopAccountInput input)
        {
            var shopAcc = await _shopAccountService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = shopAcc.Id }, shopAcc);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShopAccount(Guid id, [FromBody] ShopAccountInput input)
        {
            var result = await _shopAccountService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"ShopAccount {id} not found.");
        }
    }
}
