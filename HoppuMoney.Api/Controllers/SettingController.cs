using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingController : ControllerBase
    {
        private readonly ISettingService _settingService;

        public SettingController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SettingsOutput>>> Get()
        {
            var setting = await _settingService.GetAsync();
            return Ok(setting);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SettingsOutput>> GetById(Guid id)
        {
            var setting = await _settingService.GetByIdAsync(id);
            if (setting == null) return NotFound();
            return Ok(setting);
        }


        [HttpPost]
        public async Task<ActionResult<SettingsOutput>> Create([FromBody] SettingsInput input)
        {
            var setting = await _settingService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = setting.Id }, setting);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSetting(Guid id, [FromBody] SettingsInput input)
        {
            var result = await _settingService.UpdateSettingASync(id, input);
            return result != null ? Ok(result) : NotFound($"Setting {id} not found.");
        }

    }
}
