using JobAutomation.Domain.Entities;

namespace JobAutomation.Application.Common.Interfaces;

public interface ITokenService
{
  string GenerateAccessToken(AppUser user, IList<string> roles);
  string GenerateRefreshToken();
}
