namespace Postify_Api.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }

        public List<Comment> Comments { get; set; }
        public List<PostLike> Likes { get; set; }
        public string ImageUrl { get; set; }
    }
}
