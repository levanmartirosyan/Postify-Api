namespace Postify_Api.Models
{
    public class PostLike
    {
        public int PostLikeId { get; set; }
        public int PostId { get; set; }
        public Post Post { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }

        public DateTime LikedAt { get; set; } = DateTime.UtcNow;
    }

}
