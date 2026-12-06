using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;

namespace Degenesis.UI.Blazor.Extensions;

public class AuthenticatedHttpClientService
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ProtectedLocalStorage _localStorage;
    private readonly NavigationManager _navigationManager;
    private readonly CustomAuthenticationStateProvider _authenticationStateProvider;

    public AuthenticatedHttpClientService(
        IHttpClientFactory clientFactory,
        ProtectedLocalStorage localStorage,
        NavigationManager navigationManager,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _clientFactory = clientFactory;
        _localStorage = localStorage;
        _navigationManager = navigationManager;
        _authenticationStateProvider = authenticationStateProvider as CustomAuthenticationStateProvider
            ?? throw new InvalidOperationException("The custom authentication state provider is not registered.");
    }

    // Method to get an authentified HTTP client
    public async Task<HttpClient> GetClientAsync()
    {
        try
        {
            var tokenResult = await _localStorage.GetAsync<string>("authToken");
            var token = tokenResult.Success ? tokenResult.Value : null;

            using var apiClient = _clientFactory.CreateClient("API");
            var client = new HttpClient(new AuthTokenRefreshHandler(
                _authenticationStateProvider.GetToken,
                _authenticationStateProvider.UpdateTokenIfNewerAsync))
            {
                BaseAddress = apiClient.BaseAddress
            };

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            AddDashboardContext(client);
            return client;
        }
        catch (Exception)
        {
            using var apiClient = _clientFactory.CreateClient("API");
            var client = new HttpClient(new AuthTokenRefreshHandler(
                _authenticationStateProvider.GetToken,
                _authenticationStateProvider.UpdateTokenIfNewerAsync))
            {
                BaseAddress = apiClient.BaseAddress
            };
            AddDashboardContext(client);
            return client;
        }

    }

    private void AddDashboardContext(HttpClient client)
    {
        var path = new Uri(_navigationManager.Uri).AbsolutePath;
        if (path.Equals("/gm-dashboard", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/gm-dashboard/", StringComparison.OrdinalIgnoreCase))
            client.DefaultRequestHeaders.Add("X-Dashboard-Context", "gm");
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            var tokenResult = await _localStorage.GetAsync<string>("authToken");
            return tokenResult.Success ? tokenResult.Value : null;
        }
        catch (Exception)
        {
            return null;
        }
    }
}