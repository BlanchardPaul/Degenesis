using System.Collections;
using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Components;

namespace Degenesis.UI.Blazor.Extensions;

public abstract class AuthenticatedComponentBase : ComponentBase
{
    [Inject]
    protected AuthenticatedHttpClientService HttpClientService { get; set; } = null!;

    [Inject]
    protected NavigationManager NavigationManager { get; set; } = null!;

    [Inject]
    protected PublicApiAddress PublicApiAddress { get; set; } = null!;

    protected string PublicApiRoot => PublicApiAddress.Root;

    protected static bool MatchesSearch<T>(T item, string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return true;

        return MatchesSearchValue(item, searchTerm.Trim(), new HashSet<object>(ReferenceEqualityComparer.Instance), 0);
    }

    private static bool MatchesSearchValue(object? value, string searchTerm, HashSet<object> visited, int depth)
    {
        if (value is null || depth > 5)
            return false;

        if (value is string text)
            return text.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);

        var type = value.GetType();
        if (IsSearchableValue(type))
        {
            var displayValue = value is IFormattable formattable
                ? formattable.ToString(null, CultureInfo.CurrentCulture)
                : value.ToString();
            return displayValue?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true;
        }

        if (!type.IsValueType && !visited.Add(value))
            return false;

        if (value is IEnumerable values)
        {
            foreach (var item in values)
            {
                if (MatchesSearchValue(item, searchTerm, visited, depth + 1))
                    return true;
            }

            return false;
        }

        foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!property.CanRead || property.GetIndexParameters().Length != 0 || IsIdentifier(property.Name))
                continue;

            if (MatchesSearchValue(property.GetValue(value), searchTerm, visited, depth + 1))
                return true;
        }

        return false;
    }

    private static bool IsSearchableValue(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type.IsPrimitive
            || type.IsEnum
            || type == typeof(decimal)
            || type == typeof(DateTime)
            || type == typeof(DateTimeOffset)
            || type == typeof(TimeSpan)
            || type == typeof(DateOnly)
            || type == typeof(TimeOnly);
    }

    private static bool IsIdentifier(string propertyName)
        => propertyName.Equals("Id", StringComparison.OrdinalIgnoreCase)
            || propertyName.EndsWith("Id", StringComparison.OrdinalIgnoreCase);

    protected HttpClient? Client { get; private set; }

    protected string GetDashboardTableUrl(string endpoint)
    {
        var path = new Uri(NavigationManager.Uri).AbsolutePath;

        return path.Equals("/gm-dashboard", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/gm-dashboard/", StringComparison.OrdinalIgnoreCase)
                ? $"{endpoint}{(endpoint.Contains('?') ? "&" : "?")}ownedByCurrentGm=true"
                : endpoint;
    }
    private bool _isInitialized = false;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !_isInitialized)
        {
            _isInitialized = true;
            Client = await HttpClientService.GetClientAsync();
            await OnAuthenticatedInitializedAsync();
            StateHasChanged();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    /// <summary>
    /// Ensures that the component is initialized after the authenticated HttpClient is available.
    /// </summary>
    protected virtual async Task OnAuthenticatedInitializedAsync()
    {
        await Task.CompletedTask;
    }
}