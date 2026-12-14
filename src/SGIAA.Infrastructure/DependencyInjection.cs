using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Infrastructure.Audit;
using SGIAA.Infrastructure.Identity;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SgiaaDb")
            ?? throw new InvalidOperationException("Connection string 'SgiaaDb' não configurada.");

        services.AddDbContext<SgiaaDbContext>(options => options.UseMySQL(connectionString));

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuditoriaService, AuditoriaService>();

        return services;
    }
}
