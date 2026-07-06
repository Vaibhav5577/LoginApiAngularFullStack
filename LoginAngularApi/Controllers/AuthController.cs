using LoginAngularApi.DTOs.Authentication;
using LoginAngularApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginAngularApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        
        private readonly IEmailService _emailService;

        public AuthController(IUserService userService, IEmailService emailService)
        {
            _userService = userService;
            _emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            try
            {
                await _userService.RegisterAsync(request);

                return Ok(new { Message = "User registered successfully." });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    Error = ex.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var response = await _userService.LoginAsync(request);

            return Ok(response);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            var response = await _userService.RefreshTokenAsync(request);

            return Ok(response);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutRequestDto request)
        {
            await _userService.LogoutAsync(request);

            return Ok(new { Message = "Logged out successfully." });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto request)
        {
            await _userService.ForgotPasswordAsync(request.Email);

            return Ok(new { Message = "Password reset token generated." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
        {
            await _userService.ResetPasswordAsync(request);

            return Ok(new { Message = "Password reset successful." } );
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp(ForgotPasswordDto request)
        {
            await _emailService.GenerateOtpAsync(request.Email);

            return Ok(new { Message = "OTP sent successfully." });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto request)
        {
            var result = await _emailService.VerifyOtpAsync(request.Email,request.Otp);

            if (!result)
            {
                return BadRequest(new { Message = "Invalid or expired OTP." });
            }

            return Ok(new { Message = "OTP verified successfully." });
        }
    }
}
