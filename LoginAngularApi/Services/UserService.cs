using LoginAngularApi.DTOs.Authentication;
using LoginAngularApi.DTOs.User;
using LoginAngularApi.Middleware.Exceptions;
using LoginAngularApi.Models.Enums;
using LoginAngularApi.Models.LoginModels;
using LoginAngularApi.Repository;
using Microsoft.EntityFrameworkCore;

namespace LoginAngularApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;

        public UserService(IUserRepository userRepository, ITokenService tokenService, IEmailService emailService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _emailService = emailService;
        }

        public async Task RegisterAsync(RegisterRequestDto request)
        {
            if (request.Password != request.ConfirmPassword)
            {
                throw new ValidationException("Passwords do not match.");
            }

            var existingUser = await _userRepository.GetByEmailAsync(request.UserEmail);

            if (existingUser != null)
            {
                throw new ConflictException("Email already exists.");
            }

            var user = new UserRegistration
            {
                UserId = Guid.NewGuid(),
                UserEmail = request.UserEmail,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                MobileNumber = request.MobileNumber,
                Role = UserRole.User,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);

            await _userRepository.SaveAsync();
        }


        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.UserEmail);

            if (user == null)
            {
                throw new ValidationException("Invalid email or password.");
            }

            var passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);

            if (!passwordValid)
            {
                throw new ValidationException("Invalid email or password.");
            }

            var accessToken = _tokenService.GenerateJwtToken(user);

            var refreshToken = _tokenService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = refreshToken,
                UserId = user.UserId,
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _userRepository.AddRefreshTokenAsync(refreshTokenEntity);

            await _userRepository.SaveAsync();

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Email = user.UserEmail,
                Role = user.Role.ToString()
            };
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var storedToken = await _userRepository.GetRefreshTokenAsync(request.RefreshToken);

            if (storedToken == null)
            {
                throw new ValidationException("Invalid refresh token.");
            }

            if (storedToken.IsRevoked)
            {
                throw new Exception("Refresh token revoked.");
            }

            if (storedToken.ExpiryDate <= DateTime.UtcNow)
            {
                throw new ValidationException("Refresh token expired.");
            }

            var user = storedToken.User;

            var newAccessToken = _tokenService.GenerateJwtToken(user);

            var newRefreshToken = _tokenService.GenerateRefreshToken();

            storedToken.IsRevoked = true;

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = newRefreshToken,
                UserId = user.UserId,
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _userRepository.AddRefreshTokenAsync(refreshTokenEntity);

            await _userRepository.SaveAsync();

            return new LoginResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                Email = user.UserEmail,
                Role = user.Role.ToString()
            };
        }


        public async Task LogoutAsync(LogoutRequestDto request)
        {
            var refreshToken = await _userRepository.GetRefreshTokenAsync(request.RefreshToken);

            if (refreshToken == null)
            {
                return;
            }

            refreshToken.IsRevoked = true;

            await _userRepository.SaveAsync();
        }

        public async Task<UserResponseDto?> GetProfileAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            return new UserResponseDto
            {
                UserId = user.UserId,
                UserEmail = user.UserEmail,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MobileNumber = user.MobileNumber,
                Role = user.Role.ToString()
            };
        }

        public async Task ChangePasswordAsync(Guid userId,ChangePasswordDto request)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            var currentPasswordValid = BCrypt.Net.BCrypt.Verify(request.CurrentPassword,user.Password);

            if (!currentPasswordValid)
            {
                throw new ValidationException("Current password is incorrect.");
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                throw new ValidationException("New password and confirm password do not match.");
            }

            var emailOtp = await _emailService.GetVerifiedOtpAsync(user.UserEmail,request.Otp);

            if (emailOtp == null)
            {
                throw new ValidationException("Invalid or expired OTP.");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            emailOtp.IsUsed = true;

            await _userRepository.RevokeAllRefreshTokensAsync(userId);

            await _userRepository.UpdateAsync(user);

            await _userRepository.SaveAsync();
        }

        public async Task SendChangePasswordOtpAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            await _emailService.GenerateOtpAsync(user.UserEmail);
        }

        public async Task VerifyChangePasswordOtpAsync(Guid userId,string otp)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            var result = await _emailService.VerifyOtpAsync(user.UserEmail,otp);

            if (!result)
            {
                throw new ValidationException("Invalid or expired OTP.");
            }
        }

        public async Task UpdateProfileAsync(Guid userId, UpdateUserDto request)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.UserEmail = request.UserEmail;
            user.MobileNumber = request.MobileNumber;

            await _userRepository.UpdateAsync(user);

            await _userRepository.SaveAsync();
        }


        public async Task DeleteProfileAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            user.IsDeleted = true;

            user.DeletedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            await _userRepository.SaveAsync();
        }

        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            return users.Select(x => new UserResponseDto
            {
                UserId = x.UserId,
                UserEmail = x.UserEmail,
                FirstName = x.FirstName,
                LastName = x.LastName,
                MobileNumber = x.MobileNumber,
                Role = x.Role.ToString()
            }).ToList();
        }

        public async Task ChangeUserRoleAsync(Guid userId, string role)
        {
            var user = await _userRepository.GetByIdIncludingDeletedAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            user.Role = Enum.Parse<UserRole>(role);

            await _userRepository.UpdateAsync(user);

            await _userRepository.SaveAsync();
        }

        public async Task RestoreUserAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdIncludingDeletedAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            user.IsDeleted = false;

            user.DeletedDate = null;

            await _userRepository.UpdateAsync(user);

            await _userRepository.SaveAsync();
        }

        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            await _emailService.GenerateOtpAsync(email);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto request)
        {
            if (request.NewPassword != request.ConfirmPassword)
            {
                throw new ValidationException("Passwords do not match.");
            }

            var emailOtp = await _emailService.GetVerifiedOtpAsync(request.Email,request.Otp);

            if (emailOtp == null)
            {
                throw new ValidationException("Invalid or expired OTP.");
            }

            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            emailOtp.IsUsed = true;

            await _userRepository.UpdateAsync(user);

            await _userRepository.SaveAsync();
        }
    }
}
