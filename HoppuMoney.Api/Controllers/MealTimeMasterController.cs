using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealTimeMasterController : ControllerBase
    {
        private readonly IMealTimeMasterService _mealTimeService;

        public MealTimeMasterController(IMealTimeMasterService mealTimeService)
        {
            _mealTimeService = mealTimeService;
        }

        // GET: api/MealTimeMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MealTimeMasterOutput>>> Get()
        {
            var mealTimes = await _mealTimeService.GetAsync();
            return Ok(mealTimes);
        }

        // GET: api/MealTimeMaster/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MealTimeMasterOutput>> GetById(Guid id)
        {
            var mealTime = await _mealTimeService.GetByIdAsync(id);
            if (mealTime == null) return NotFound();
            return Ok(mealTime);
        }

        // POST: api/MealTimeMaster
        [HttpPost]
        public async Task<ActionResult<MealTimeMasterOutput>> Create([FromBody] MealTimeMasterInput input)
        {
            var mealTime = await _mealTimeService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = mealTime.Id }, mealTime);
        }

        // PUT: api/MealTimeMaster/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MealTimeMasterInput input)
        {
            var updatedMealTime = await _mealTimeService.UpdateAsync(id, input);
            return updatedMealTime != null ? Ok(updatedMealTime) : NotFound($"MealTimeMaster {id} not found.");
        }
    }
}
