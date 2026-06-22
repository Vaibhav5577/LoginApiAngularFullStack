using LoginAngularApi.Models.LoginModels;

namespace LoginAngularApi.Services
{
    public interface ITokenService
    {
        string GenerateJwtToken(UserRegistration user);

        string GenerateRefreshToken();
    }
}
