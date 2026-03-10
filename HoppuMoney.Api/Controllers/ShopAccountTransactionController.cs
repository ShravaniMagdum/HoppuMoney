using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopAccountTransactionController : ControllerBase
    {
        private readonly IShopAccountTransactionService _shopAccountTransactionService;

        public ShopAccountTransactionController(IShopAccountTransactionService shopAccountTransactionService)
        {
            _shopAccountTransactionService = shopAccountTransactionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopAccountTransactionOutput>>> Get()
        {
            var shopAccTrans = await _shopAccountTransactionService.GetAsync();
            return Ok(shopAccTrans);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopAccountTransactionOutput>> GetById(Guid id)
        {
            var shopAccTrans = await _shopAccountTransactionService.GetByIdAsync(id);
            if (shopAccTrans == null) return NotFound();
            return Ok(shopAccTrans);
        }

        [HttpPost]
        public async Task<ActionResult<ShopAccountTransactionOutput>> Create([FromBody] ShopAccountTransactionInput input)
        {
            var shopAccTrans = await _shopAccountTransactionService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = shopAccTrans.Id }, shopAccTrans);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShopAccountTransaction(Guid id, [FromBody] ShopAccountTransactionInput input)
        {
            var result = await _shopAccountTransactionService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"ShopAccountTransaction {id} not found.");
        }
    }
}
