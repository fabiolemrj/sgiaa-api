using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>Factory de design-time para gerar migrations via `dotnet ef`.</summary>
public class SgiaaDbContextFactory : IDesignTimeDbContextFactory<SgiaaDbContext>
{
    public SgiaaDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__SgiaaDb")
            ?? throw new InvalidOperationException(
                "Variável de ambiente 'ConnectionStrings__SgiaaDb' não definida. Defina a string de conexão antes de gerar migrations.");

        var options = new DbContextOptionsBuilder<SgiaaDbContext>()
            .UseMySQL(connectionString)
            .Options;

        return new SgiaaDbContext(options);
    }
}
