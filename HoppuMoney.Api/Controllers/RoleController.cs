using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleOutput>>> Get()
        {
            var role = await _roleService.GetAsync();
            return Ok(role);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<RoleOutput>> GetById(Guid id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }

        [HttpPost]
        public async Task<ActionResult<RoleOutput>> Create([FromBody] RoleInput input)
        {
            var role = await _roleService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = role.Id }, role);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RoleInput input)
        {
            var result = await _roleService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"Role {id} not found.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _roleService.DeleteAsync(id);
            if (!result) return NotFound($"Role {id} not found.");
            return Ok($"Role {id} deleted successfully.");
        }

    }
}
