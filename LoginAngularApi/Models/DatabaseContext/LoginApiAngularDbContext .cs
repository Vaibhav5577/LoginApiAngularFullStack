using LoginAngularApi.Models.LoginModels;
using Microsoft.EntityFrameworkCore;

namespace LoginAngularApi.Models.DatabaseContext
{
    public class LoginApiAngularDbContext : DbContext
    {
        public LoginApiAngularDbContext(DbContextOptions<LoginApiAngularDbContext> options) : base(options) { }

        public DbSet<UserRegistration> Users { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<EmailOtp> EmailOtps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRegistration>().HasKey(x => x.UserId);

            modelBuilder.Entity<RefreshToken>().HasKey(x => x.Id);


            modelBuilder.Entity<UserRegistration>()
                .HasMany(x => x.RefreshTokens)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
