using API.Extensions;
using API.Middleware;
using Business.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder);
builder.Services.AddBusinessServices();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();
await app.Services.SeedRolesAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsProduction())
    app.UseMiddleware<ApiExceptionLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(c => { c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_1; });
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors("AllowFront");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<SlidingJwtRefreshMiddleware>();
app.MapApplicationEndpoints();
app.UseHttpsRedirection();
app.MapHub<RoomChatHub>("/roomchathub").RequireCors("AllowFront");

app.Run();
