namespace Postify_Api.Application.DTOs
{
    public class PasswordRecoveryDTO
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string RepeatPassword { get; set; } = default!;
    }

}
