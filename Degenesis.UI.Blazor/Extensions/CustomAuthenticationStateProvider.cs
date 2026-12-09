using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace Degenesis.UI.Blazor.Extensions;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly ProtectedLocalStorage _protectedLocalStorage;
    private readonly ILogger<CustomAuthenticationStateProvider> _logger;
    private readonly SemaphoreSlim _tokenUpdateLock = new(1, 1);

    public CustomAuthenticationStateProvider(
        ProtectedLocalStorage protectedLocalStorage,
        ILogger<CustomAuthenticationStateProvider> logger)
    {
        _protectedLocalStorage = protectedLocalStorage;
        _logger = logger;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await GetToken();
        return await BuildAuthenticationStateAsync(token);
    }

    public async Task UpdateTokenIfNewerAsync(string token)
    {
        await _tokenUpdateLock.WaitAsync();
        try
        {
            var currentToken = await GetToken();
            if (!string.IsNullOrEmpty(currentToken)
                && GetTokenExpiry(currentToken) >= GetTokenExpiry(token))
            {
                return;
            }

            await _protectedLocalStorage.SetAsync("authToken", token);
        }
        finally
        {
            _tokenUpdateLock.Release();
        }
    }

    public async Task SetToken(string token)
    {
        try
        {
            if (string.IsNullOrEmpty(token))
            {
                await _protectedLocalStorage.DeleteAsync("authToken");
            }
            else
            {
                await _protectedLocalStorage.SetAsync("authToken", token);
            }
        }
        catch (Exception ex) when (IsPrerenderInteropException(ex))
        {
            // During prerender, browser storage is not yet available. We continue with the in-memory state.
        }

        var authState = await BuildAuthenticationStateAsync(token);
        NotifyAuthenticationStateChanged(Task.FromResult(authState));
    }

    private async Task<AuthenticationState> BuildAuthenticationStateAsync(string? token)
    {
        try
        {
            if (string.IsNullOrEmpty(token))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }
        catch
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }

    public async Task<string?> GetToken()
    {
        try
        {
            var tokenResult = await _protectedLocalStorage.GetAsync<string>("authToken");
            var token = tokenResult.Success ? tokenResult.Value : null;
            if (string.IsNullOrEmpty(token))
                return null;

            if (GetTokenExpiry(token) <= DateTime.UtcNow)
            {
                await _protectedLocalStorage.DeleteAsync("authToken");
                return null;
            }

            return token;
        }
        catch (CryptographicException exception)
        {
            _logger.LogWarning(exception, "Stored authentication token cannot be decrypted; removing it and requiring sign-in.");
            await _protectedLocalStorage.DeleteAsync("authToken");
            return null;
        }
        catch (SecurityTokenException exception)
        {
            _logger.LogWarning(exception, "Stored authentication token is invalid; removing it and requiring sign-in.");
            await _protectedLocalStorage.DeleteAsync("authToken");
            return null;
        }
        catch (Exception ex) when (IsPrerenderInteropException(ex))
        {
            return null;
        }
    }

    private static bool IsPrerenderInteropException(Exception exception)
    {
        return exception is JSDisconnectedException
            || (exception is InvalidOperationException
                && exception.Message.Contains("JavaScript interop calls cannot be issued at this time", StringComparison.OrdinalIgnoreCase));
    }

    private static DateTime GetTokenExpiry(string jwt) =>
        new JwtSecurityTokenHandler().ReadJwtToken(jwt).ValidTo;

    private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(jwt);
        return token.Claims.Select(claim =>
            claim.Type == "role" ? new Claim(ClaimTypes.Role, claim.Value) : claim);
    }
}