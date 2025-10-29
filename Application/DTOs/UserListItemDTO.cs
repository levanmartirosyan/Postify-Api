namespace Postify_Api.Application.DTOs
{
    public class UserListItemDTO
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string? AvatarLink { get; set; }
        public string Role { get; set; } = "User";
    }
}
