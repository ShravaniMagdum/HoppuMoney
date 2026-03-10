using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ErrorLogController : ControllerBase
    {
        private readonly IErrorLogService _errorLogService;

        public ErrorLogController(IErrorLogService errorLogService)
        {
            _errorLogService = errorLogService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ErrorLogOutput>>> Get()
        {
            var errorLog = await _errorLogService.GetAsync();
            return Ok(errorLog);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ErrorLogOutput>> GetById(Guid id)
        {
            var errorLog = await _errorLogService.GetByIdAsync(id);
            if (errorLog == null) return NotFound();
            return Ok(errorLog);
        }

        [HttpPost]
        public async Task<ActionResult<ErrorLogOutput>> Create([FromBody] ErrorLogInput input)
        {
            var errorLog = await _errorLogService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = errorLog.Id }, errorLog);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ErrorLogInput input)
        {
            var result = await _errorLogService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"ErrorLog {id} not found.");
        }
    }
}
