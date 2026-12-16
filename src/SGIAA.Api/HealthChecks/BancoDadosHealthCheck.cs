using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Api.HealthChecks;

public class BancoDadosHealthCheck : IHealthCheck
{
    private readonly SgiaaDbContext _db;

    public BancoDadosHealthCheck(SgiaaDbContext db) => _db = db;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _db.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("Conexão com o MySQL disponível.")
                : HealthCheckResult.Unhealthy("Sem conexão com o MySQL.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Falha ao verificar conexão com o MySQL.", ex);
        }
    }
}
