using System.ComponentModel.DataAnnotations;

namespace Postify_Api.DTOs
{
    public class RegistrationDTO
    {
        [Required]
        public string DisplayName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        [Required]
        public string AvatarLink { get; set; }
    }
}
