using System.Net.Http.Headers;

namespace Degenesis.UI.Blazor.Extensions;

internal sealed class AuthTokenRefreshHandler(
    Func<Task<string?>> getToken,
    Func<string, Task> onTokenRefreshed) : DelegatingHandler(new HttpClientHandler())
{
    private const string RefreshTokenHeader = "X-Auth-Token";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await getToken();
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode
            && response.Headers.TryGetValues(RefreshTokenHeader, out var tokenValues))
        {
            var refreshedToken = tokenValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(refreshedToken))
                await onTokenRefreshed(refreshedToken);
        }

        return response;
    }
}
