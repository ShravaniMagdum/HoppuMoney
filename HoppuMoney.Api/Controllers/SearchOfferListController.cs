using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchOfferListController : ControllerBase
    {
        private readonly ISearchOfferListService _searchOfferListService;

        public SearchOfferListController(ISearchOfferListService searchOfferListService)
        {
            _searchOfferListService = searchOfferListService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SearchOfferListOutput>>> Get()
        {
            var offer = await _searchOfferListService.GetAsync();
            return Ok(offer);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<SearchOfferListOutput>> GetById(Guid id)
        {
            var offer = await _searchOfferListService.GetByIdAsync(id);
            if (offer == null) return NotFound();
            return Ok(offer);
        }

        [HttpPost]
        public async Task<ActionResult<SearchOfferListOutput>> Create([FromBody] SearchOfferListInput input)
        {
            var offer = await _searchOfferListService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] SearchOfferListInput input)
        {
            var result = await _searchOfferListService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"SearchOfferList {id} not found.");
        }

    }
}
