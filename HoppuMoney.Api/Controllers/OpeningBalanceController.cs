using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpeningBalanceController : ControllerBase
    {
        private readonly IOpeningBalanceService _openingBalanceService;

        public OpeningBalanceController(IOpeningBalanceService openingBalanceService)
        {
            _openingBalanceService = openingBalanceService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OpeningBalanceOutput>>> Get()
        {
            var openingBalance = await _openingBalanceService.GetAsync();
            return Ok(openingBalance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<OpeningBalanceOutput>> GetById(Guid id)
        {
            var openingBalance = await _openingBalanceService.GetByIdAsync(id);
            if (openingBalance == null) return NotFound();
            return Ok(openingBalance);
        }

        [HttpPost]
        public async Task<ActionResult<OpeningBalanceOutput>> Create([FromBody] OpeningBalanceInput input)
        {
            var openingBalance = await _openingBalanceService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = openingBalance.Id }, openingBalance);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] OpeningBalanceInput input)
        {
            var result = await _openingBalanceService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"OpeningBalance {id} not found.");
        }
    }
}
