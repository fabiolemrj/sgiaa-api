using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGIAA.Application.Contracts.Audit;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Comunicacao;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Infrastructure.Audit;
using SGIAA.Infrastructure.Comunicacao;
using SGIAA.Infrastructure.Identity;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SgiaaDb")
            ?? throw new InvalidOperationException("Connection string 'SgiaaDb' não configurada.");

        services.AddDbContext<SgiaaDbContext>(options => options
            .UseMySQL(connectionString)
            .AddInterceptors(new MySqlMigrationLockInterceptor()));

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuditoriaService, AuditoriaService>();
        services.AddScoped<IAuditoriaConsultaRepository, AuditoriaConsultaRepository>();
        services.AddScoped<IUsuarioPerfilRepository, UsuarioPerfilRepository>();
        services.AddScoped<IPerfilPermissaoRepository, PerfilPermissaoRepository>();

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IAmbienteRecursoRepository, AmbienteRecursoRepository>();
        services.AddScoped<IAgendaRepository, AgendaRepository>();
        services.AddScoped<ICalendarioQueryRepository, CalendarioQueryRepository>();
        services.AddScoped<IReorganizacaoRepository, ReorganizacaoRepository>();
        services.AddScoped<IEmailQueryRepository, EmailQueryRepository>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();

        return services;
    }
}
