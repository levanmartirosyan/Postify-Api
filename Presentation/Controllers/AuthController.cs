using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Postify_Api.Application.DTOs;
using Postify_Api.Application.Services.Auth;
using Postify_Api.Data;
using Postify_Api.DTOs;
using Postify_Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Postify_Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IAuthService _auth;


        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ServiceResponse<int>>> Register([FromBody] RegistrationDTO dto)
        {
            if (dto is null) 
                return BadRequest("Invalid registration data.");

            var result = await _auth.Register(dto);

            if (!result.IsSuccess) 
                return BadRequest(result.ErrorMessage);
            return Ok(result); 
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var result = await _auth.Login(dto);
            if (!result.IsSuccess)
                return Unauthorized(result.ErrorMessage);

            return Ok(new { token = result.Data });
        }

        [HttpPost("send-verification-code")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> RequestVerification(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return BadRequest("Email is required.");
            var result = await _auth.SendVerificationCode(email);
            if (!result.IsSuccess) return BadRequest(result.ErrorMessage);
            return Ok(result); 
        }

        [HttpPost("verify-email")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> VerifyEmail(string email, string code)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(code))
                return BadRequest("Email and code are required.");

            var result = await _auth.VerifyEmail(email, code);
            if (!result.IsSuccess) 
                return BadRequest(result.ErrorMessage);

            return Ok(result); 
        }

        [HttpPost("recover-password")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> RecoverPassword([FromBody] PasswordRecoveryDTO dto)
        {
            var result = await _auth.RecoverPassword(dto);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
