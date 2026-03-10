using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryOutput>>> Get()
        {
            var category = await _categoryService.GetAsync();
            return Ok(category);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryOutput>> GetById(Guid id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<CategoryOutput>> Create([FromBody] CategoryInput input)
        {
            var category = await _categoryService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CategoryInput input)
        {
            var result = await _categoryService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"Category {id} not found.");
        }
    }
}
