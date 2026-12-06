using System.Text.Json;

namespace API.Middleware;

public sealed class ApiExceptionLoggingMiddleware(
    RequestDelegate next,
    IHostEnvironment environment,
    ILogger<ApiExceptionLoggingMiddleware> logger)
{
    private const int MaxLogLines = 10_000;
    private static readonly SemaphoreSlim FileLock = new(1, 1);
    private readonly string _logFilePath = Path.Combine(environment.ContentRootPath, "Logs", "api-exceptions.log");

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            try
            {
                await LogExceptionAsync(context, exception);
            }
            catch (Exception loggingException)
            {
                logger.LogError(loggingException, "Unable to write the API exception to the log file.");
            }

            throw;
        }
    }

    private async Task LogExceptionAsync(HttpContext context, Exception exception)
    {
        await FileLock.WaitAsync();
        try
        {
            var directory = Path.GetDirectoryName(_logFilePath)
                ?? throw new InvalidOperationException("The API exception log directory could not be determined.");
            Directory.CreateDirectory(directory);

            var entry = JsonSerializer.Serialize(new
            {
                Timestamp = DateTimeOffset.UtcNow,
                context.Request.Method,
                Path = context.Request.Path.Value,
                Exception = exception.ToString()
            });

            await File.AppendAllTextAsync(_logFilePath, entry + Environment.NewLine);

            var lines = await File.ReadAllLinesAsync(_logFilePath);
            if (lines.Length > MaxLogLines)
                await File.WriteAllLinesAsync(_logFilePath, lines[^MaxLogLines..]);
        }
        finally
        {
            FileLock.Release();
        }
    }
}
