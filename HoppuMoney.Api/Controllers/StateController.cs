using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateService _stateService;

        public StateController(IStateService stateService)
        {
            _stateService = stateService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StateOutput>>> Get()
        {
            var state = await _stateService.GetAsync();
            return Ok(state);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StateOutput>> GetById(Guid id)
        {
            var state = await _stateService.GetByIdAsync(id);
            if (state == null) return NotFound();
            return Ok(state);
        }

        [HttpPost]
        public async Task<ActionResult<StateOutput>> Create([FromBody] StateInput input)
        {
            var state = await _stateService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = state.Id }, state);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateState(Guid id, [FromBody] StateInput input)
        {
            var result = await _stateService.UpdateStateASync(id, input);
            return result != null ? Ok(result) : NotFound($"State {id} not found.");
        }

    }
}
