namespace Postify_Api.Domain.Entities
{
    public class EmailVerification
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string CodeHash { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
