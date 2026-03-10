using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HoppuMoney.Domain.Services;
using HoppuMoney.Models.Input;

using HoppuMoney.Models.Output;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HoppuMoney.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OTPController : ControllerBase
    {
        private readonly IOTPService _otpService;

        public OTPController(IOTPService otpService)
        {
            _otpService = otpService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OTPOutput>>> Get()
        {
            var otps = await _otpService.GetAsync();
            return Ok(otps);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OTPOutput>> GetById(Guid id)
        {
            var otp = await _otpService.GetByIdAsync(id);
            if (otp == null) return NotFound();
            return Ok(otp);
        }

        [HttpPost]
        public async Task<ActionResult<OTPOutput>> Create([FromBody] OTPInput input)
        {
            var otp = await _otpService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = otp.Id }, otp);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] OTPInput input)
        {
            var result = await _otpService.UpdateAsync(id, input);
            return result != null ? Ok(result) : NotFound($"OTP {id} not found.");
        }


    }
}
