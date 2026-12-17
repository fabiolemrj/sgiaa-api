
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Api.HealthChecks;

public class BancoDadosHealthCheck : IHealthCheck
{
    private readonly SgiaaDbContext _db;

    public BancoDadosHealthCheck(SgiaaDbContext db)
    {
        _db = db;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var connection = _db.Database.GetDbConnection();

        try
        {
            await connection.OpenAsync(cancellationToken);

            Console.WriteLine(
                "CONEXÃO COM MARIADB ESTABELECIDA COM SUCESSO.");

            return HealthCheckResult.Healthy(
                "Conexão com o MariaDB disponível.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(
                $"ERRO REAL DE CONEXÃO: {ex}");

            return HealthCheckResult.Unhealthy(
                "Falha ao conectar com MariaDB.", ex);
        }
        finally
        {
            if (connection.State ==
                System.Data.ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }
    }
}
