using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

internal sealed class PostgresHealthCheck(NpgsqlDataSource? database = null) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (database is null)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL is not configured.");
        }

        await using var command = database.CreateCommand("SELECT 1");
        try
        {
            await command.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (NpgsqlException)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL is unavailable.");
        }
    }
}
