using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityOfferController : ControllerBase
    {
        private readonly ICityOfferService _cityOfferService;

        public CityOfferController(ICityOfferService cityOfferService)
        {
            _cityOfferService = cityOfferService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityOfferOutput>>> Get()
        {
            var cityOffer = await _cityOfferService.GetAsync();
            return Ok(cityOffer);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CityOfferOutput>> GetById(Guid id)
        {
            var cityOffer = await _cityOfferService.GetByIdAsync(id);
            if (cityOffer == null) return NotFound();
            return Ok(cityOffer);
        }

        [HttpPost]
        public async Task<ActionResult<CityOfferOutput>> Create([FromBody] CityOfferInput input)
        {
            var cityOffer = await _cityOfferService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = cityOffer.Id }, cityOffer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CityOfferInput input)
        {
            var result = await _cityOfferService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"CityOffer {id} not found.");
        }
    }
}
