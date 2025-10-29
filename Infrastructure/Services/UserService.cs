using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Postify_Api.Application.DTOs;
using Postify_Api.Application.Services.User;
using Postify_Api.Data;
using Postify_Api.DTOs;
using Postify_Api.Models;

namespace Postify_Api.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<User> _userManager;

        public UserService(ApplicationDbContext dbContext, UserManager<User> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        private static bool IsAdminOrOwner(string? role) => role == "Admin" || role == "Owner";

        public async Task<ServiceResponse<UserProfileDTO>> GetMyProfile(string userId)
        {
            var r = new ServiceResponse<UserProfileDTO>();

            var user = await _dbContext.users
                .Include(u => u.Posts).ThenInclude(p => p.Likes)
                .Include(u => u.Comments)
                .Include(u => u.LikedPosts)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "User not found.";
                return r;
            }

            r.IsSuccess = true;
            r.Data = new UserProfileDTO
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                AvatarLink = user.AvatarLink,
                Email = user.Email,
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
            return r;
        }

        public async Task<ServiceResponse<UserDTO>> EditUser(string targetUserId, UserUpdateDTO dto, string requesterId, string? requesterRole)
        {
            var r = new ServiceResponse<UserDTO>();
            var target = await _dbContext.users.FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (target is null)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "User not found.";
                return r;
            }

            var isSelf = targetUserId == requesterId;
            var isAdmin = IsAdminOrOwner(requesterRole);

            if (!isSelf && !isAdmin)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "You are not allowed to edit this user.";
                return r;
            }

            if (!string.IsNullOrWhiteSpace(dto.DisplayName)) target.DisplayName = dto.DisplayName;
            if (!string.IsNullOrWhiteSpace(dto.AvatarLink)) target.AvatarLink = dto.AvatarLink;

            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                if (!isAdmin)
                {
                    r.IsSuccess = false;
                    r.ErrorMessage = "Only Admin/Owner can change roles.";
                    return r;
                }
                var allowed = new[] { "User", "Admin", "Owner" };
                if (!allowed.Contains(dto.Role))
                {
                    r.IsSuccess = false;
                    r.ErrorMessage = "Invalid role.";
                    return r;
                }
                target.Role = dto.Role;
            }

            await _dbContext.SaveChangesAsync();

            r.IsSuccess = true;
            r.Data = new UserDTO
            {
                Id = target.Id,
                DisplayName = target.DisplayName,
                AvatarLink = target.AvatarLink
            };
            return r;
        }

        public async Task<ServiceResponse<string>> AddUser(AdminCreateUserDTO dto, string requesterRole)
        {
            var r = new ServiceResponse<string>();
            if (!IsAdminOrOwner(requesterRole))
            {
                r.IsSuccess = false;
                r.ErrorMessage = "Only Admin/Owner can add users.";
                return r;
            }

            var exists = await _userManager.FindByEmailAsync(dto.Email);
            if (exists is not null)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "Email is already registered.";
                return r;
            }

            var allowed = new[] { "User", "Admin", "Owner" };
            var role = allowed.Contains(dto.Role) ? dto.Role : "User";

            var user = new User
            {
                Email = dto.Email,
                UserName = dto.Email,
                DisplayName = dto.DisplayName,
                AvatarLink = dto.AvatarLink,
                Role = role,
                EmailConfirmed = true
            };

            var create = await _userManager.CreateAsync(user, dto.Password);
            if (!create.Succeeded)
            {
                r.IsSuccess = false;
                r.ErrorMessage = string.Join("; ", create.Errors.Select(e => e.Description));
                return r;
            }

            r.IsSuccess = true;
            r.Data = user.Id;
            return r;
        }

        public async Task<ServiceResponse<string>> DeleteUser(string targetUserId, string requesterId, string? requesterRole)
        {
            var r = new ServiceResponse<string>();
            var target = await _userManager.FindByIdAsync(targetUserId);

            if (target is null)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "User not found.";
                return r;
            }

            var isSelf = targetUserId == requesterId;
            var isAdmin = IsAdminOrOwner(requesterRole);

            if (!isSelf && !isAdmin)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "You are not allowed to delete this user.";
                return r;
            }


            var result = await _userManager.DeleteAsync(target);
            if (!result.Succeeded)
            {
                r.IsSuccess = false;
                r.ErrorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
                return r;
            }

            r.IsSuccess = true;
            r.Data = "User deleted.";
            return r;
        }

        public async Task<ServiceResponse<List<UserDTO>>> GetAllUsers(string requesterRole)
        {
            var r = new ServiceResponse<List<UserDTO>>();
            if (!IsAdminOrOwner(requesterRole))
            {
                r.IsSuccess = false;
                r.ErrorMessage = "Only Admin/Owner can view all users.";
                return r;
            }

            var list = await _dbContext.users
                .OrderBy(u => u.DisplayName)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    DisplayName = u.DisplayName!,
                    AvatarLink = u.AvatarLink
                })
                .ToListAsync();

            r.IsSuccess = true;
            r.Data = list;
            return r;
        }
    }
}
