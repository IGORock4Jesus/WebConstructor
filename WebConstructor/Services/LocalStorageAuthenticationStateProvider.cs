using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace WebConstructor.Services;

public class LocalStorageAuthenticationStateProvider(ProtectedLocalStorage storage)
    : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
    private const string StorageSection = "user-session";

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            ProtectedBrowserStorageResult<UserSession> getSessionResult =
                await storage.GetAsync<UserSession>(StorageSection);
            UserSession? session = getSessionResult.Success ? getSessionResult.Value : null;
            if (session is null)
            {
                return new AuthenticationState(Anonymous);
            }

            ClaimsPrincipal claimsPrincipal = CreateClaimsPrincipal(session);
            return new AuthenticationState(claimsPrincipal);
        }
        catch
        {
            return new AuthenticationState(Anonymous);
        }
    }

    public async Task MarkUserAsAuthenticated(UserSession session)
    {
        await storage.SetAsync(StorageSection, session);
        ClaimsPrincipal claimsPrincipal = CreateClaimsPrincipal(session);
        this.NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(claimsPrincipal))
        );
    }

    public async Task MarkUserAsLoggedOut()
    {
        await storage.DeleteAsync(StorageSection);
        this.NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    private static ClaimsPrincipal CreateClaimsPrincipal(UserSession session)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.Name, session.Email),
            new(ClaimTypes.Email, session.Email),
            new(ClaimTypes.NameIdentifier, session.Id),
        ];

        foreach (string role in session.Roles)
        {
            claims.Add(new(ClaimTypes.Role, role));
        }

        return new(new ClaimsIdentity(claims, "CustomAuth"));
    }
}

public record UserSession(string Id, string Email, List<string> Roles);
