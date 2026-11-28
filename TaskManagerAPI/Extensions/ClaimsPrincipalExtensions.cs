using System.Security.Claims;
using TaskManagerAPI.Exceptions;

namespace TaskManagerAPI.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedException("Invalid user identity");

            return userId;
        }
    }
}
