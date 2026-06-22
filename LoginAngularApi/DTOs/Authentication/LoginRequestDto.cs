using System.ComponentModel.DataAnnotations;

namespace LoginAngularApi.DTOs.Authentication
{
    public class LoginRequestDto
    {
        [Required]
        [EmailAddress]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
