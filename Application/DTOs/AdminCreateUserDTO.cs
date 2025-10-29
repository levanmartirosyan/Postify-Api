namespace Postify_Api.Application.DTOs
{
    public class AdminCreateUserDTO
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string? AvatarLink { get; set; }
        public string Role { get; set; } = "User";
    }
}
