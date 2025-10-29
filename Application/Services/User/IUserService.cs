using Postify_Api.Application.DTOs;
using Postify_Api.DTOs;
using Postify_Api.Models;

namespace Postify_Api.Application.Services.User
{
    public interface IUserService
    {
        Task<ServiceResponse<UserProfileDTO>> GetMyProfile(string userId);
        Task<ServiceResponse<UserDTO>> EditUser(string targetUserId, UserUpdateDTO dto, string requesterId, string? requesterRole);
        Task<ServiceResponse<string>> AddUser(AdminCreateUserDTO dto, string requesterRole);
        Task<ServiceResponse<string>> DeleteUser(string targetUserId, string requesterId, string? requesterRole);
        Task<ServiceResponse<List<UserDTO>>> GetAllUsers(string requesterRole);
    }
}
