using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.API.Services;

/// <summary>
/// Reads the authenticated student's ID from the current HTTP request claims.
/// </summary>
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? StudentId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var rawId = user?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? user?.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(rawId, out var studentId) ? studentId : null;
        }
    }
}
