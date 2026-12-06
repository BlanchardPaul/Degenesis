namespace Degenesis.UI.Blazor.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<AuthenticatedHttpClientService>();
        services.AddScoped<RoomConnectionService>();
        return services;
    }
}