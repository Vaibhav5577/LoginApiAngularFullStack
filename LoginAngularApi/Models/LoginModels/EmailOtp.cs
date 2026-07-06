namespace LoginAngularApi.Models.LoginModels
{
    public class EmailOtp
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string OtpCode { get; set; } = string.Empty;

        public DateTime ExpiryTime { get; set; }

        public bool IsVerified { get; set; }

        public bool IsUsed { get; set; }
    }
}
