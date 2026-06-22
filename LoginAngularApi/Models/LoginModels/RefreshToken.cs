namespace LoginAngularApi.Models.LoginModels
{
    public class RefreshToken
    {
        public Guid Id { get; set; }

        public string Token { get; set; } = string.Empty;

        public DateTime ExpiryDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsRevoked { get; set; }

        public Guid UserId { get; set; }

        public UserRegistration User { get; set; } = null!;
    }
}
