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
    public class AdvertisementController : ControllerBase
    {
        private readonly IAdvertisementService _advertisementService;

        public AdvertisementController(IAdvertisementService advertisementService)
        {
            _advertisementService = advertisementService;
        }

        [HttpGet]
       
        public async Task<ActionResult<IEnumerable<AdvertisementOutput>>> Get()
        {
            var advertisement = await _advertisementService.GetAsync();
            return Ok(advertisement);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<AdvertisementOutput>> GetById(Guid id)
        {
            var advertisement = await _advertisementService.GetByIdAsync(id);
            if (advertisement == null) return NotFound();
            return Ok(advertisement);
        }

        [HttpPost]
        public async Task<ActionResult<AdvertisementOutput>> Create([FromBody] AdvertisementInput input)
        {
            var advertisement = await _advertisementService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = advertisement.Id }, advertisement);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] AdvertisementInput input)
        {
            var result = await _advertisementService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"Advertisement {id} not found.");
        }
    }
}
