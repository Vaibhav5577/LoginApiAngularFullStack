using LoginAngularApi.Models.LoginModels;

namespace LoginAngularApi.Repository
{
    public interface IUserRepository
    {
        Task<UserRegistration?> GetByEmailAsync(string email);

        Task<UserRegistration?> GetByIdAsync(Guid id);

        Task AddAsync(UserRegistration user);

        Task UpdateAsync(UserRegistration user);

        Task SaveAsync();

        Task AddRefreshTokenAsync(RefreshToken refreshToken);

        Task<RefreshToken?> GetRefreshTokenAsync(string token);

        Task DeleteRefreshTokenAsync(RefreshToken refreshToken);

        Task<List<UserRegistration>> GetAllUsersAsync();

        Task<UserRegistration?> GetByIdIncludingDeletedAsync(Guid id);

        Task<UserRegistration?> GetByResetTokenAsync(string token);

        Task RevokeAllRefreshTokensAsync(Guid userId);
    }
}
