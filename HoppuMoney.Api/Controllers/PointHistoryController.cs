using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointHistoryController : ControllerBase
    {
        private readonly IPointHistoryService _pointHistoryService;

        public PointHistoryController(IPointHistoryService pointHistoryService)
        {
            _pointHistoryService = pointHistoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PointHistoryOutput>>> Get()
        {
            var pointHistory = await _pointHistoryService.GetAsync();
            return Ok(pointHistory);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<PointHistoryOutput>> GetById(Guid id)
        {
            var pointHistory = await _pointHistoryService.GetByIdAsync(id);
            if (pointHistory == null) return NotFound();
            return Ok(pointHistory);
        }

        [HttpPost]
        public async Task<ActionResult<PointHistoryOutput>> Create([FromBody] PointHistoryInput input)
        {
            var pointHistory = await _pointHistoryService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = pointHistory.Id }, pointHistory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PointHistoryInput input)
        {
            var result = await _pointHistoryService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"PointHistory {id} not found.");
        }
    }
}
