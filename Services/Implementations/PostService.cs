using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Postify_Api.Data;
using Postify_Api.DTOs;
using Postify_Api.Models;
using Postify_Api.Services.Interfaces;
using System.Security.Claims;

namespace Postify_Api.Services.Implementations
{
    public class PostService : IPostService
    {
        private readonly ApplicationDbContext _dbContext;

        public PostService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<PostDTO>> GetAllPosts(string? userId)
        {
            return await _dbContext.posts
                .Include(p => p.User)
                .Include(p => p.Comments).ThenInclude(c => c.User)
                .Include(p => p.Likes)
                .Select(p => new PostDTO
                {
                    PostId = p.PostId,
                    Title = p.Title,
                    Content = p.Content,
                    CreatedAt = p.CreatedAt,
                    ImageUrl = p.ImageUrl,
                    Author = new UserDTO
                    {
                        Id = p.User.Id,
                        DisplayName = p.User.DisplayName,
                        AvatarLink = p.User.AvatarLink
                    },
                    Comments = p.Comments.Select(c => new CommentDTO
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
                    }).ToList(),
                    LikesCount = p.Likes.Count,
                    IsLiked = userId != null && p.Likes.Any(l => l.UserId == userId)
                })
                .ToListAsync();
        }

        public async Task<PostDTO> CreatePost(string userId, CreatePostDTO dto)
        {
            var post = new Post
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                ImageUrl = dto.ImageUrl
            };

            _dbContext.posts.Add(post);
            await _dbContext.SaveChangesAsync();

            return new PostDTO
            {
                PostId = post.PostId,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                ImageUrl = post.ImageUrl,
                Author = new UserDTO
                {
                    Id = userId,
                    DisplayName = _dbContext.users.FirstOrDefault(u => u.Id == userId)?.DisplayName,
                    AvatarLink = _dbContext.users.FirstOrDefault(u => u.Id == userId)?.AvatarLink
                },
                Comments = new List<CommentDTO>(),
                LikesCount = 0,
                IsLiked = false
            };
        }

        public async Task<PostDTO?> EditPost(int postId, EditPostDTO editPostDTO, string userId, ClaimsPrincipal user)
        {
            var post = await _dbContext.posts
                .Include(p => p.User)
                .Include(p => p.Comments).ThenInclude(c => c.User)
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.PostId == postId);

            if (post == null)
                return null;

            if (post.UserId != userId && !user.IsInRole("Admin") && !user.IsInRole("Owner"))
                throw new UnauthorizedAccessException("You can only edit your own posts.");

            post.Title = editPostDTO.Title ?? post.Title;
            post.Content = editPostDTO.Content ?? post.Content;
            post.ImageUrl = editPostDTO.ImageUrl ?? post.ImageUrl;

            await _dbContext.SaveChangesAsync();

            return new PostDTO
            {
                PostId = post.PostId,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                ImageUrl = post.ImageUrl,
                Author = new UserDTO
                {
                    Id = post.User.Id,
                    DisplayName = post.User.DisplayName,
                    AvatarLink = post.User.AvatarLink
                },
                Comments = post.Comments.Select(c => new CommentDTO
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
                }).ToList(),
                LikesCount = post.Likes.Count
            };
        }
    }
}
