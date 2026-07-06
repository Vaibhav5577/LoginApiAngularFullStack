using LoginAngularApi.Authentication;
using LoginAngularApi.Models.DatabaseContext;
using LoginAngularApi.Models.LoginModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;

namespace LoginAngularApi.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly LoginApiAngularDbContext _context;

        public EmailService(IOptions<EmailSettings> emailSettings, LoginApiAngularDbContext context)
        {
            _emailSettings = emailSettings.Value;
            _context = context;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));

            message.To.Add(MailboxAddress.Parse(toEmail));

            message.Subject = subject;

            message.Body = new TextPart("html")
            {
                Text = body
            };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync(_emailSettings.Host, _emailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(_emailSettings.UserName, _emailSettings.Password);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }

        public async Task GenerateOtpAsync(string email)
        {
            var random = new Random();

            var otp = random.Next(100000, 999999).ToString();

            var emailOtp = new EmailOtp
            {
                Email = email,
                OtpCode = otp,
                ExpiryTime = DateTime.UtcNow.AddMinutes(2),
                IsVerified = false,
                IsUsed = false
            };

            _context.EmailOtps.Add(emailOtp);

            await _context.SaveChangesAsync();

            var body = $"""
                <h2>LoginAngular</h2>

                <p>Your OTP code is:</p>

                <h1>{otp}</h1>

                <p>This code will expire in 5 minutes.</p>

                <p>If you didn't request this, please ignore this email.</p>
                """;

            await SendEmailAsync( email,"LoginAngular - Verification Code",body);
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            var emailOtp = await _context.EmailOtps.OrderByDescending(x => x.ExpiryTime)
                                                   .FirstOrDefaultAsync(x =>x.Email == email && x.OtpCode == otp && !x.IsUsed);

            if (emailOtp == null)
            {
                return false;
            }

            if (emailOtp.ExpiryTime < DateTime.UtcNow)
            {
                return false;
            }

            emailOtp.IsVerified = true;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<EmailOtp?> GetVerifiedOtpAsync(string email,string otp)
        {
            return await _context.EmailOtps
                .OrderByDescending(x => x.ExpiryTime)
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.OtpCode == otp &&
                    x.IsVerified &&
                    !x.IsUsed &&
                    x.ExpiryTime > DateTime.UtcNow);
        }

    }
}
