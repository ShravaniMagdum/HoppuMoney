using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopDetailController : ControllerBase
    {
        private readonly IShopDetailService _shopDetailService;
        public ShopDetailController(IShopDetailService shopDetailService)
        {
            _shopDetailService = shopDetailService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopDetailOutput>>> Get()
        {
            var shop = await _shopDetailService.GetAsync();
            return Ok(shop);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ShopDetailOutput>> GetById(Guid id)
        {
            var shop = await _shopDetailService.GetByIdAsync(id);
            if (shop == null) return NotFound();
            return Ok(shop);
        }


        [HttpPost]
        public async Task<ActionResult<ShopDetailOutput>> Create([FromForm] ShopDetailInput input)
        {
            if (input.Avatar == null || input.Avatar.Length == 0)
            {
                return BadRequest("Profile image is required.");
            }

            string fileName = input.Avatar.FileName;

            // Define path to save the image
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Profile");

            // Ensure the folder exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await input.Avatar.CopyToAsync(stream);
            }

            // Call service method to save to DB
            var shop = await _shopDetailService.CreateAsync(input, fileName);

            return CreatedAtAction(nameof(GetById), new { id = shop.Id }, shop);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] ShopDetailInput input)
        {
            var existingShop = await _shopDetailService.GetByIdAsync(id);
            if (existingShop == null)
            {
                return NotFound("Shop not found.");
            }

            string fileName = existingShop.Avatar; // Keep old image if not updated

            // If a new image is uploaded, save it and update the filename
            if (input.Avatar != null && input.Avatar.Length > 0)
            {
                fileName = Path.GetFileName(input.Avatar.FileName);
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Profile");

                // Ensure the folder exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Save the new file
                string filePath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await input.Avatar.CopyToAsync(stream);
                }
            }

            // Call service method to update the record
            var updatedShop = await _shopDetailService.UpdateAsync(id, input, fileName);

            if (updatedShop == null)
            {
                return StatusCode(500, "Update failed.");
            }

            return Ok(updatedShop);
        }

    }
}
