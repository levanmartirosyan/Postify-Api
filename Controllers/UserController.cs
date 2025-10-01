using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Postify_Api.Data;
using Postify_Api.DTOs;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace Postify_Api.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public UserController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<UserProfileDTO>> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("Invalid token.");
            }

            var user = await _dbContext.users
                .Include(u => u.Posts)
                .ThenInclude(p => p.Likes)
                .Include(u => u.Comments)
                .Include(u => u.LikedPosts)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var profileDto = new UserProfileDTO
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                AvatarLink = user.AvatarLink,
                Role = user.Role,
                Posts = user.Posts.Select(p => new PostDTO
                {
                    PostId = p.PostId,
                    Title = p.Title,
                    Content = p.Content,
                    CreatedAt = p.CreatedAt,
                    LikesCount = p.Likes.Count,
                    IsLiked = p.Likes.Any(l => l.UserId == userId)
                }).ToList(),
                Comments = user.Comments.Select(c => new CommentDTO
                {
                    CommentId = c.CommentId,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    User = new UserDTO
                    {
                        Id = user.Id,
                        DisplayName = user.DisplayName,
                        AvatarLink = user.AvatarLink
                    }
                }).ToList(),
                LikedPostIds = user.LikedPosts.Select(l => l.PostId).ToList()
            };

            return Ok(profileDto);
        }
    }
}
