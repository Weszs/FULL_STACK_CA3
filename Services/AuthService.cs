using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace DriveNow.Services;

public sealed class AuthService : AuthenticationStateProvider
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public bool Login(string username, string password)
    {
        if (!string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase)
            || password != "DriveNow123!")
        {
            return false;
        }

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, "admin"),
            new Claim(ClaimTypes.GivenName, "DriveNow Administrator"),
            new Claim(ClaimTypes.Role, "Administrator")
        ], authenticationType: "DriveNow");

        _currentUser = new ClaimsPrincipal(identity);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        return true;
    }

    public void Logout()
    {
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(_currentUser));
}
