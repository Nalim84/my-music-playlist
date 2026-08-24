using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MMP.Api.Common;

public static class ClaimsPrincipalExtensions
{

    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var raw = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                  ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(raw, out var userId)
            ? userId
            : throw new UnauthorizedAccessException("Token does not carry a valid user id.");
    }
}
