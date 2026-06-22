using System.ComponentModel.DataAnnotations;

namespace LoginAngularApi.DTOs.User
{
    public class UpdateUserRoleDto
    {
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
