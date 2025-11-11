using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace RATI_SHOP.Common;

public static class ControllerBaseExtensions
{
    public static int GetUserId(this ControllerBase controller)
    {
        var userIdClaim = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        if (!int.TryParse(userIdClaim, out int userId))
        {
            throw new InvalidOperationException("User ID claim is not a valid integer.");
        }

        return userId;
    }
}