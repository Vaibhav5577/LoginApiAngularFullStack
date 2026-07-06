using LoginAngularApi.DTOs.Authentication;
using LoginAngularApi.DTOs.User;
using LoginAngularApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoginAngularApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var profile = await _userService.GetProfileAsync(Guid.Parse(userId));

            return Ok(profile);
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateUserDto request)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            await _userService.UpdateProfileAsync(Guid.Parse(userId), request);

            return Ok(new { Message = "Profile updated successfully." });
        }

        [Authorize]
        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteProfile()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            await _userService.DeleteProfileAsync(Guid.Parse(userId));

            return Ok(new { Message = "User deleted successfully." });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto request)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            await _userService.ChangePasswordAsync(Guid.Parse(userId),request);

            return Ok(new { Message = "Password changed successfully." });

        }

        [Authorize]
        [HttpPost("change-password/send-otp")]
        public async Task<IActionResult> SendChangePasswordOtp()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            await _userService.SendChangePasswordOtpAsync(Guid.Parse(userId));

            return Ok(new { Message = "OTP sent successfully." });
        }

        [Authorize]
        [HttpPost("change-password/verify-otp")]
        public async Task<IActionResult> VerifyChangePasswordOtp(VerifyChangePasswordOtpDto request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            await _userService.VerifyChangePasswordOtpAsync(Guid.Parse(userId),request.Otp);

            return Ok(new{ Message = "OTP verified successfully."});
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet("admin")]
        public IActionResult Admin()
        {
            return Ok(new { Message = "Admin Access Granted" });
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            return Ok(users);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}/role")]
        public async Task<IActionResult> ChangeRole(Guid id,UpdateUserRoleDto request)
        {
            await _userService.ChangeUserRoleAsync(
                id,
                request.Role);

            return Ok(new { Message = "Role updated successfully." });
        }

        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}/restore")]
        public async Task<IActionResult> RestoreUser(Guid id)
        {
            await _userService.RestoreUserAsync(id);

            return Ok(new { Message = "User restored successfully." });
        }
    }
}
