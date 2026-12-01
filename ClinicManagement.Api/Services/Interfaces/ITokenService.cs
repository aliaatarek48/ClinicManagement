using ClinicManagement.Api.Entities.Identity;

namespace ClinicManagement.Api.Services.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(ApplicationUser user, IList<string> roles);
    string CreateRefreshToken();
}
