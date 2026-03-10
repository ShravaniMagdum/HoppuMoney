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
    public class SalesmanController : ControllerBase
    {
        private readonly ISalesmanService _salesmanService;

        public SalesmanController (ISalesmanService salesmanService)
        {
            _salesmanService = salesmanService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesmanOutput>>> Get()
        {
            var salesman = await _salesmanService.GetAsync();
            return Ok(salesman);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async  Task<ActionResult<SalesmanOutput>> GetById(Guid id)
        {
            var salesman = await _salesmanService.GetByIdAsync(id);
            if(salesman == null) return NotFound();
            return Ok(salesman);
        }

        //[HttpPost]
        //public async Task<ActionResult<SalesmanOutput>> Create([FromBody] SalesmanInput input)
        //{
        //    var salesman = await _salesmanService.CreateAsync(input);
        //    return CreatedAtAction(nameof(GetById), new { id = salesman.Id }, salesman);
        //}

        [HttpPost]
        public async Task<ActionResult<SalesmanOutput>> Create([FromForm] SalesmanInput input)
        {
            if (input.ProfilePhoto == null || input.ProfilePhoto.Length == 0)
            {
                return BadRequest("Profile image is required.");
            }

            string fileName = input.ProfilePhoto.FileName;

            // Define path to save the image
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Salesman");

            // Ensure the folder exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await input.ProfilePhoto.CopyToAsync(stream);
            }

            // Call service method to save to DB
            var salesman = await _salesmanService.CreateAsync(input, fileName);

            return CreatedAtAction(nameof(GetById), new { id = salesman.Id }, salesman);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] SalesmanInput input)
        {
            var existingSalesman = await _salesmanService.GetByIdAsync(id);
            if (existingSalesman == null)
            {
                return NotFound("Salesman not found.");
            }

            string fileName = existingSalesman.ProfilePhoto; // Keep old image if not updated

            // If a new image is uploaded, save it and update the filename
            if (input.ProfilePhoto != null && input.ProfilePhoto.Length > 0)
            {
                fileName = Path.GetFileName(input.ProfilePhoto.FileName);
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", "Salesman");

                // Ensure the folder exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Save the new file
                string filePath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await input.ProfilePhoto.CopyToAsync(stream);
                }
            }

            // Call service method to update the record
            var updatedShop = await _salesmanService.UpdateAsync(id, input, fileName);

            if (updatedShop == null)
            {
                return StatusCode(500, "Update failed.");
            }

            return Ok(updatedShop);
        }
    }
}
