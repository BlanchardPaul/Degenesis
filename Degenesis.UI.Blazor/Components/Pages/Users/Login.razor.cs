using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Users;
using Degenesis.UI.Blazor.Extensions;
using MudBlazor;
using System.Text.Json;

namespace Degenesis.UI.Blazor.Components.Pages.Users;

public partial class Login
{
    private UserLoginDto loginModel = new();

    private async Task HandleLogin()
    {
        var response = await Client!.PostAsJsonAsync("/users/login", loginModel);
        Result<string>? result;
        try
        {
            result = await response.Content.ReadFromJsonAsync<Result<string>>();
        }
        catch (JsonException exception)
        {
            var requestUri = response.RequestMessage?.RequestUri;
            Logger.LogError(exception,
                "Login API returned a non-JSON or invalid response. Status: {StatusCode}; URL: {RequestUri}",
                (int)response.StatusCode,
                requestUri);
            Snackbar.Add(
                $"The API returned an invalid response (HTTP {(int)response.StatusCode}). Check ApiBaseUrl. URL: {requestUri}",
                Severity.Error);
            return;
        }

        if (!response.IsSuccessStatusCode)
        {
            Snackbar.Add(result?.Error ?? "Unknown error", Severity.Error);
            return;
        }
        var token = result?.Value;
        if (string.IsNullOrEmpty(token))
        {
            Snackbar.Add("Token is null or empty.", Severity.Error);
            return;
        }
        var authStateProvider = (CustomAuthenticationStateProvider)AuthenticationStateProvider;
        await authStateProvider.SetToken(token);
        Snackbar.Add("Successfuly logged in.", Severity.Success);
        NavigationManager.NavigateTo("/");

    }

    private void NavigateToRegister()
    {
        NavigationManager.NavigateTo("/register");
    }

    private void NavigateToManual()
    {
        NavigationManager.NavigateTo("/manual-account");
    }

    private void NavigateToDegenesisOfficialWebsite()
    {
        NavigationManager.NavigateTo("https://degenesis.com");
    }
}