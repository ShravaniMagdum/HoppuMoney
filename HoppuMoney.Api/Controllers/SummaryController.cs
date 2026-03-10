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
    public class SummaryController : ControllerBase
    {
        private readonly ISummaryService _summaryService;

        public SummaryController(ISummaryService summaryService)
        {
            _summaryService = summaryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SummaryOutput>>> Get()
        {
            var summary = await _summaryService.GetAsync();
            return Ok(summary);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<SummaryOutput>> GetById(Guid id)
        {
            var summary = await _summaryService.GetByIdAsync(id);
            if (summary == null) return NotFound();
            return Ok(summary);
        }

        [HttpPost]
        public async Task<ActionResult<SummaryOutput>> Create([FromBody] SummaryInput input)
        {
            var summary = await _summaryService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = summary.Id }, summary);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] SummaryInput input)
        {
            var result = await _summaryService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"Summary {id} not found.");
        }


    }
}
