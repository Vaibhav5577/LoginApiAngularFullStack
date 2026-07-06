using LoginAngularApi.Models.DatabaseContext;
using LoginAngularApi.Models.LoginModels;
using Microsoft.EntityFrameworkCore;

namespace LoginAngularApi.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly LoginApiAngularDbContext _context;

        public UserRepository(LoginApiAngularDbContext context)
        {
            _context = context;
        }

        public async Task<UserRegistration?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(x =>x.UserEmail == email && !x.IsDeleted);
        }

        public async Task<UserRegistration?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(x =>x.UserId == id && !x.IsDeleted);
        }

        public async Task AddAsync(UserRegistration user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task UpdateAsync(UserRegistration user)
        {
            _context.Users.Update(user);

            await Task.CompletedTask;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            return await _context.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.Token == token && !x.IsRevoked);
        }

        public async Task DeleteRefreshTokenAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Remove(refreshToken);

            await Task.CompletedTask;
        }

        public async Task<List<UserRegistration>> GetAllUsersAsync()
        {
            return await _context.Users.Where(x => !x.IsDeleted).ToListAsync();
        }

        public async Task<UserRegistration?> GetByIdIncludingDeletedAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.UserId == id);
        }

        public async Task<UserRegistration?> GetByResetTokenAsync(string token)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.PasswordResetToken == token && !x.IsDeleted);
        }

        public async Task RevokeAllRefreshTokensAsync(Guid userId)
        {
            var tokens = await _context.RefreshTokens.Where(x => x.UserId == userId && !x.IsRevoked).ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }
        }
    }
}
