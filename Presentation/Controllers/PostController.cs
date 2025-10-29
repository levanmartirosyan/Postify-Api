using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Postify_Api.Data;
using Postify_Api.DTOs;
using Postify_Api.Models;
using Postify_Api.Services.Implementations;
using Postify_Api.Services.Interfaces;
using System.Security.Claims;

namespace Postify_Api.Controllers
{
    [Route("api/posts")]
    [ApiController]
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IPostService _IPostService;

        public PostController(ApplicationDbContext dbContext, IPostService IPostService)
        {
            _dbContext = dbContext;
            _IPostService = IPostService;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<ActionResult<List<PostDTO>>> GetAllPosts()
        {
            var userId = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var posts = await _IPostService.GetAllPosts(userId);
            return Ok(posts);
        }

        [HttpPost("create")]
        [Authorize]
        public async Task<ActionResult<PostDTO>> CreatePost(CreatePostDTO createPostDTO)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("Invalid token.");
            }

            var post = await _IPostService.CreatePost(userId, createPostDTO);
            return Ok(post);
        }


        [HttpPut("edit/{postId}")]
        [Authorize]
        public async Task<ActionResult<PostDTO>> EditPost(int postId, EditPostDTO editPostDTO)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("Invalid token.");

            try
            {
                var result = await _IPostService.EditPost(postId, editPostDTO, userId, User);
                if (result == null)
                    return NotFound("Post not found.");

                return Ok(result);
            }
            catch 
            {
                return StatusCode(403, "You are not allowed to edit this post.");
            }
        }

        [HttpDelete("delete/{postId}")]
        [Authorize]
        public async Task<ActionResult> DeletePost(int postId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (userId == null)
            {
                return Unauthorized("Invalid token.");
            }
                

            var post = await _dbContext.posts
                .Include(p => p.Comments)
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.PostId == postId);

            if (post == null)
            {
                return NotFound("Post not found.");
            }               

            if (post.UserId != userId && role != "Admin" && role != "Owner")
            {
                return StatusCode(403, "You are not allowed to delete this post.");
            }

            _dbContext.postsLikes.RemoveRange(post.Likes);
            _dbContext.comments.RemoveRange(post.Comments);

            _dbContext.posts.Remove(post);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Post deleted successfully." });
        }

        [HttpPost("{postId}/like")]
        [Authorize]
        public async Task<ActionResult> ToggleLike(int postId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("Invalid token.");
            }

            var post = await _dbContext.posts.FindAsync(postId);
            if (post == null)
            {
                return NotFound("Post not found.");
            }

            var existingLike = await _dbContext.postsLikes
                .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

            if (existingLike != null)
            {
                _dbContext.postsLikes.Remove(existingLike);
                await _dbContext.SaveChangesAsync();

                return Ok(new { message = "Like removed (disliked)." });
            }
            else
            {
                var like = new PostLike
                {
                    PostId = postId,
                    UserId = userId,
                    LikedAt = DateTime.UtcNow
                };

                _dbContext.postsLikes.Add(like);
                await _dbContext.SaveChangesAsync();

                return Ok(new { message = "Post liked successfully." });
            }
        }

        [HttpGet("comments/{postId}")]
        public async Task<ActionResult<List<CommentDTO>>> GetComments(int postId)
        {
            var comments = await _dbContext.comments
                .Where(c => c.PostId == postId)
                .Include(c => c.User)
                .Select(c => new CommentDTO
                {
                    CommentId = c.CommentId,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    User = new UserDTO
                    {
                        Id = c.User.Id,
                        DisplayName = c.User.DisplayName,
                        AvatarLink = c.User.AvatarLink
                    }
                })
                .ToListAsync();

            return Ok(comments);
        }
    }
}
