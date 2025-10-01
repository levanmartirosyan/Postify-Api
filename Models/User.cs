using Microsoft.AspNetCore.Identity;

namespace Postify_Api.Models
{
    public class User : IdentityUser
    {
        public string DisplayName { get; set; }
        public string AvatarLink { get; set; }
        public string Role {  get; set; }

        public List<Post> Posts { get; set; }
        public List<Comment> Comments { get; set; }
        public List<PostLike> LikedPosts { get; set; }

    }
}
