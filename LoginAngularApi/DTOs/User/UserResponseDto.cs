namespace LoginAngularApi.DTOs.User
{
    public class UserResponseDto
    {
        public Guid UserId { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
