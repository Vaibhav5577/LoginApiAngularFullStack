using LoginAngularApi.Authentication;
using LoginAngularApi.Models.LoginModels;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace LoginAngularApi.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail,string subject,string body);

        Task GenerateOtpAsync(string email);

        Task<bool> VerifyOtpAsync(string email, string otp);

        Task<EmailOtp?> GetVerifiedOtpAsync(string email, string otp);
    }
}
