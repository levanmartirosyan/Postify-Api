namespace Postify_Api.DTOs
{
    public class PostDTO
    {
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserDTO Author { get; set; }
        public List<CommentDTO> Comments { get; set; }

        public int LikesCount { get; set; }
        public bool IsLiked { get; set; }
        public string ImageUrl { get; set; }

    }

}
