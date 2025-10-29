using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Postify_Api.Application.DTOs;
using Postify_Api.Application.Services.User;
using Postify_Api.Data;
using Postify_Api.DTOs;
using Postify_Api.Models;
using System.Security.Claims;

namespace Postify_Api.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _users;

        public UserController(IUserService userService)
        {
            _users = userService;
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<UserProfileDTO>>> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
                return Unauthorized(new ServiceResponse<UserProfileDTO> { IsSuccess = false, ErrorMessage = "Invalid token." });

            var result = await _users.GetMyProfile(userId);
            if (!result.IsSuccess && result.ErrorMessage == "User not found.") return NotFound(result);
            return Ok(result);
        }

        [HttpPut("edit/{id}")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<UserDTO>>> EditUser(string id, [FromBody] UserUpdateDTO dto)
        {
            var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var requesterRole = User.FindFirstValue(ClaimTypes.Role);
            var result = await _users.EditUser(id, dto, requesterId, requesterRole);

            if (!result.IsSuccess && result.ErrorMessage == "User not found.") return NotFound(result);
            if (!result.IsSuccess && result.ErrorMessage.Contains("not allowed"))
                return StatusCode(StatusCodes.Status403Forbidden, result);

            return Ok(result);
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin,Owner")]
        public async Task<ActionResult<ServiceResponse<string>>> AddUser([FromBody] AdminCreateUserDTO dto)
        {
            var role = User.FindFirstValue(ClaimTypes.Role) ?? "User";
            var result = await _users.AddUser(dto, role);
            if (!result.IsSuccess && result.ErrorMessage.Contains("Only Admin/Owner"))
                return StatusCode(StatusCodes.Status403Forbidden, result);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete/{id}")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<string>>> DeleteUser(string id)
        {
            var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var requesterRole = User.FindFirstValue(ClaimTypes.Role);
            var result = await _users.DeleteUser(id, requesterId, requesterRole);

            if (!result.IsSuccess && result.ErrorMessage == "User not found.") return NotFound(result);
            if (!result.IsSuccess && result.ErrorMessage.Contains("not allowed"))
                return StatusCode(StatusCodes.Status403Forbidden, result);

            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin,Owner")]
        public async Task<ActionResult<ServiceResponse<List<UserDTO>>>> GetAll()
        {
            var role = User.FindFirstValue(ClaimTypes.Role) ?? "User";
            var result = await _users.GetAllUsers(role);
            if (!result.IsSuccess && result.ErrorMessage.Contains("Only Admin/Owner"))
                return StatusCode(StatusCodes.Status403Forbidden, result);
            return Ok(result);
        }
    }
}
