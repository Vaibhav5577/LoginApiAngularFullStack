using LoginAngularApi.DTOs.Authentication;
using LoginAngularApi.DTOs.User;

namespace LoginAngularApi.Services
{
    public interface IUserService
    {
        Task RegisterAsync(RegisterRequestDto request);

        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);

        Task LogoutAsync(LogoutRequestDto request);

        Task<UserResponseDto?> GetProfileAsync(Guid userId);

        Task ChangePasswordAsync(Guid userId,ChangePasswordDto request);

        Task SendChangePasswordOtpAsync(Guid userId);

        Task VerifyChangePasswordOtpAsync(Guid userId,string otp);

        Task ForgotPasswordAsync(string email);

        Task ResetPasswordAsync(ResetPasswordDto request);

        Task UpdateProfileAsync(Guid userId, UpdateUserDto request);

        Task DeleteProfileAsync(Guid userId);

        Task<List<UserResponseDto>> GetAllUsersAsync();

        Task ChangeUserRoleAsync(Guid userId,string role);

        Task RestoreUserAsync(Guid userId);
    }
}
