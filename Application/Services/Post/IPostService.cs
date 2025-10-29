using Postify_Api.DTOs;
using System.Security.Claims;

namespace Postify_Api.Services.Interfaces
{
    public interface IPostService
    {
        Task<List<PostDTO>> GetAllPosts(string? userId);
        Task<PostDTO> CreatePost(string userId, CreatePostDTO dto);
        Task<PostDTO?> EditPost(int postId, EditPostDTO editPostDTO, string userId, ClaimsPrincipal user);
    }
}
