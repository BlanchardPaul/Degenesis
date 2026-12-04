using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Text.RegularExpressions;

namespace API.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await ExecuteAsync(context, transaction, """
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock
                @Resource = N'Degenesis.InitialSeed',
                @LockMode = N'Exclusive',
                @LockOwner = N'Transaction',
                @LockTimeout = 60000;
            IF @result < 0
                THROW 51000, 'Could not acquire the database initialization lock.', 1;
            """);

        if (!await IsDatabaseEmptyAsync(context))
        {
            await transaction.CommitAsync();
            return;
        }

        var seedPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "seed.sql");
        var script = await File.ReadAllTextAsync(seedPath);
        script = Regex.Replace(script, @"(?im)^\s*USE\s+\[[^]]+\]\s*;?\s*(?:\r?\n|$)", string.Empty);

        foreach (var batch in Regex.Split(script, @"(?im)^\s*GO\s*(?:--.*)?$"))
        {
            if (!string.IsNullOrWhiteSpace(batch))
                await ExecuteAsync(context, transaction, batch);
        }

        await transaction.CommitAsync();
    }

    private static async Task<bool> IsDatabaseEmptyAsync(ApplicationDbContext context)
    {
        const string sql = """
            DECLARE @hasData bit = 0;
            DECLARE @sql nvarchar(max);

            SELECT @sql = STRING_AGG(
                CAST('IF EXISTS (SELECT 1 FROM ' + QUOTENAME(s.name) + '.' + QUOTENAME(t.name) + ') SET @hasData = 1;' AS nvarchar(max)),
                CHAR(10))
            FROM sys.tables AS t
            INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
            WHERE t.is_ms_shipped = 0
                AND t.name <> '__EFMigrationsHistory';

            EXEC sys.sp_executesql @sql, N'@hasData bit OUTPUT', @hasData OUTPUT;
            SELECT CAST(CASE WHEN @hasData = 0 THEN 1 ELSE 0 END AS int) AS [Value];
            """;

        var values = await context.Database.SqlQueryRaw<int>(sql).ToListAsync();
        return values.Count == 1 && values[0] == 1;
    }

    private static async Task ExecuteAsync(ApplicationDbContext context, IDbContextTransaction transaction, string sql)
    {
        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }
}
