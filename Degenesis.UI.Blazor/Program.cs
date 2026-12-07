using Degenesis.UI.Blazor.Components;
using Degenesis.UI.Blazor.Extensions;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddApplicationServices();
builder.Services.AddAuthentication();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Public", policy => policy.RequireAssertion(context => true));

var apiBaseUrl = builder.Configuration["ApiBaseUrl"];
if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var apiUri)
    || (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("A valid absolute API URL must be configured in 'ApiBaseUrl'.");
}

if (!apiUri.AbsoluteUri.EndsWith('/'))
    apiUri = new Uri(apiUri.AbsoluteUri + "/");

var publicApiBaseUrl = builder.Configuration["PublicApiBaseUrl"] ?? apiUri.AbsoluteUri;
if (!Uri.TryCreate(publicApiBaseUrl, UriKind.Absolute, out var publicApiUri)
    || (publicApiUri.Scheme != Uri.UriSchemeHttp && publicApiUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("A valid absolute API URL must be configured in 'PublicApiBaseUrl'.");
}

builder.Services.AddSingleton(new PublicApiAddress(publicApiUri));
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = apiUri;
});

// Pour que les services qui dépendent de HttpClient puissent l'injecter simplement
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();