using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using MongoDB.Bson;

namespace WebConstructor.Services;

public sealed class AuthService(AuthenticationStateProvider authenticationStateProvider)
{
    public async Task<ObjectId> GetUserId()
    {
        AuthenticationState state = await authenticationStateProvider.GetAuthenticationStateAsync();
        string? identifier = state.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(identifier))
        {
            throw new InvalidOperationException("Cannot to get user id");
        }

        return new ObjectId(identifier);
    }
}
