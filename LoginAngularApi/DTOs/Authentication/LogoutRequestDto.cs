using System.ComponentModel.DataAnnotations;

namespace LoginAngularApi.DTOs.Authentication
{
    public class LogoutRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
