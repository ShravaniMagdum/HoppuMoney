using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefferalBonusController : ControllerBase
    {
        private readonly IRefferalBonusService _refferalBonusService;

        public RefferalBonusController(IRefferalBonusService refferalBonusService)
        {
            _refferalBonusService = refferalBonusService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RefferalBonusOutput>>> Get()
        {
            var refferalBonus = await _refferalBonusService.GetAsync();
            return Ok(refferalBonus);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<RefferalBonusOutput>> GetById(Guid id)
        {
            var refferalBonus = await _refferalBonusService.GetByIdAsync(id);
            if (refferalBonus == null) return NotFound();
            return Ok(refferalBonus);
        }

        [HttpPost]
        public async Task<ActionResult<RefferalBonusOutput>> Create([FromBody] RefferalBonusInput input)
        {
            var refferalBonus = await _refferalBonusService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = refferalBonus.Id }, refferalBonus);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RefferalBonusInput input)
        {
            var result = await _refferalBonusService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"RefferalBonus {id} not found.");
        }
    }
}
