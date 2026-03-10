using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MessageOutput>>> Get()
        {
            var messages = await _messageService.GetAsync();
            return Ok(messages);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MessageOutput>> GetById(Guid id)
        {
            var message = await _messageService.GetByIdAsync(id);
            if (message == null) return NotFound();
            return Ok(message);
        }

        [HttpPost]
        public async Task<ActionResult<MessageOutput>> Create([FromBody] MessageInput input)
        {
            var msg = await _messageService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = msg.Id }, msg);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMessage(Guid id, [FromBody] MessageInput input)
        {
            var result = await _messageService.UpdateMessageASync(id, input);
            return result != null ? Ok(result) : NotFound($"Message {id} not found.");
        }
    }
}
