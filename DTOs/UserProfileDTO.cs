namespace Postify_Api.DTOs
{
    public class UserProfileDTO
    {
        public string Id { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string AvatarLink { get; set; }
        public string Role { get; set; }

        public List<PostDTO> Posts { get; set; }
        public List<CommentDTO> Comments { get; set; }
        public List<int> LikedPostIds { get; set; } 
    }

}
