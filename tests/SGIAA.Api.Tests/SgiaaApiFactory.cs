using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Api.Tests;

/// <summary>
/// Fábrica de testes de integração da API. Substitui o MySQL por SQLite em memória,
/// mantendo o pipeline HTTP, autenticação, autorização, DI e casos de uso reais.
/// </summary>
public sealed class SgiaaApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@sgiaa.test";
    public const string AdminPassword = "Senha@Admin123";
    public const string ExtraUserEmail = "extra@sgiaa.test";
    public const string ExtraUserPassword = "Senha@Extra123";

    private const string SigningKey = "chave-de-assinatura-para-testes-de-integracao-com-tamanho-suficiente-123456";

    private readonly string _dbPath = Path.Combine(
        Path.GetTempPath(),
        $"sgiaa-api-tests-{Guid.NewGuid():N}.db");
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:SgiaaDb", "Server=localhost;Database=sgiaa_test;");
        builder.UseSetting("Jwt:Issuer", "SGIAA.Tests");
        builder.UseSetting("Jwt:Audience", "SGIAA.Tests");
        builder.UseSetting("Jwt:SigningKey", SigningKey);
        builder.UseSetting("Jwt:AccessTokenMinutes", "60");
        builder.UseSetting("Jwt:RefreshTokenDays", "7");
        builder.UseSetting("Cors:Origins:0", "http://localhost");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<SgiaaDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<SgiaaDbContext>>();
            services.AddDbContext<SgiaaDbContext>(options => options.UseSqlite($"DataSource={_dbPath}"));
        });
    }

    public async Task EnsureInitializedAsync()
    {
        if (_initialized)
        {
            return;
        }

        await _initLock.WaitAsync();
        try
        {
            if (_initialized)
            {
                return;
            }

            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<SgiaaDbContext>();
            await db.Database.EnsureCreatedAsync();
            await DatabaseSeeder.SeedAsync(
                Services,
                AdminEmail,
                AdminPassword,
                [
                    new SeedUser
                    {
                        Nome = "Usuário Extra",
                        Email = ExtraUserEmail,
                        Senha = ExtraUserPassword,
                        Perfil = "Administrador"
                    }
                ]);

            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _initLock.Dispose();
            foreach (var sufixo in new[] { string.Empty, "-wal", "-shm" })
            {
                try
                {
                    File.Delete($"{_dbPath}{sufixo}");
                }
                catch (IOException)
                {
                    // Arquivo temporário de teste; remoção é apenas limpeza.
                }
            }
        }
    }
}
