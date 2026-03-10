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
    public class OffersController : ControllerBase
    {
        private readonly IOffersService _offersService;

        public OffersController(IOffersService offersService)
        {
            
            _offersService = offersService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OffersOutput>>> Get()
        {
            var offers = await _offersService.GetAsync();
            return Ok(offers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OffersOutput>> GetById(Guid id)
        {
            var offers = await _offersService.GetByIdAsync(id);
            if (offers == null) return NotFound();
            return Ok(offers);
        }

      

        [HttpPost]
        public async Task<ActionResult<OffersOutput>> Create([FromForm] OffersInput input)
        {
            if (input.Image == null || input.Image.Length == 0)
            {
                return BadRequest("Offer image is required.");
            }

            string fileName = input.Image.FileName;

            // Define path to save the image
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Offer");

            // Ensure the folder exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await input.Image.CopyToAsync(stream);
            }

            // Call service method to save to DB
            var offers = await _offersService.CreateAsync(input, fileName);

            return CreatedAtAction(nameof(GetById), new { id = offers.Id }, offers);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] OffersInput input)
        {
            var existingOffer = await _offersService.GetByIdAsync(id);
            if (existingOffer == null)
            {
                return NotFound("Offer not found.");
            }

            string fileName = existingOffer.Image; // Keep old image if not updated

            // If a new image is uploaded, save it and update the filename
            if (input.Image != null && input.Image.Length > 0)
            {
                fileName = Path.GetFileName(input.Image.FileName);
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Offers");

                // Ensure the folder exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Save the new file
                string filePath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await input.Image.CopyToAsync(stream);
                }
            }

            // Call service method to update the record
            var updatedOffer = await _offersService.UpdateAsync(id, input, fileName);

            if (updatedOffer == null)
            {
                return StatusCode(500, "Update failed.");
            }

            return Ok(updatedOffer);
        }

    }
}
