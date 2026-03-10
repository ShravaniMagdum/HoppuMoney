using HoppuMoney.Domain.Services;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopPointingController : ControllerBase
    {
        private readonly IShopPointingService _shopPointingService;
        public ShopPointingController(IShopPointingService shopPointingService)
        {
            _shopPointingService = shopPointingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopPointingOutput>>> Get()
        {
            var shoppointing = await _shopPointingService.GetAsync();
            return Ok(shoppointing);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopPointingOutput>> GetById(Guid id)
        {
            var shoppointing = await _shopPointingService.GetByIdAsync(id);
            if (shoppointing == null) return NotFound();
            return Ok(shoppointing);
        }

        [HttpPost]
        public async Task<ActionResult<ShopPointingOutput>> Create([FromBody] ShopPointingInput input)
        {
            var shoppointing = await _shopPointingService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = shoppointing.Id }, shoppointing);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ShopPointingInput input)
        {
            var result = await _shopPointingService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"ShopPointing {id} not found.");
        }
    }
}
