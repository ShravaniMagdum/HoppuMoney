using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AlertController : ControllerBase
    {
        private readonly IAlertService _alertService;
        public AlertController(IAlertService alertService)
        {
            _alertService = alertService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlertOutput>>> Get()
        {
            var alert = await _alertService.GetAsync();
            return Ok(alert);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<AlertOutput>> GetById(Guid id)
        {
            var alert = await _alertService.GetByIdAsync(id);
            if (alert == null) return NotFound();
            return Ok(alert);
        }
        [HttpPost]
        public async Task<ActionResult<AlertOutput>> Create([FromBody] AlertInput input)
        {
            var alert = await _alertService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = alert.Id }, alert);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] AlertInput input)
        {
            var result = await _alertService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"Alert {id} not found.");
        }
    }
}
