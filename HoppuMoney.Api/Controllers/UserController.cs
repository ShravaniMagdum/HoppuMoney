using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost]
        public async Task<ActionResult<UserOutput>> Create([FromBody] UserInput input)
        {
            var user = await _userService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginWithOTP([FromBody] LoginInputDto input)
        {
            var response = await _userService.LoginWithOTPAsync(input);
            return Ok(response);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP([FromBody] OTPVerifyInput input)
        {
            var result = await _userService.VerifyOTPAsync(input);
            if (result == null)
                return BadRequest("Invalid or expired OTP");

            return Ok(result); // return token & user info
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleOutput>>> Get()
        {
            var user = await _userService.GetAsync();
            return Ok(user);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserOutput>> GetById(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserInput input)
        {
            var result = await _userService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"User {id} not found.");
        }
    }
}
