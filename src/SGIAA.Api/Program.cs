using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SGIAA.Api.Authorization;
using SGIAA.Api.Exceptions;
using SGIAA.Api.HealthChecks;
using SGIAA.Api.Services;
using SGIAA.Application.Academico;
using SGIAA.Application.Agenda;
using SGIAA.Application.Ambientes;
using SGIAA.Application.Auditoria;
using SGIAA.Application.Auth;
using SGIAA.Application.Comunicacao;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Cursos;
using SGIAA.Application.Disciplinas;
using SGIAA.Application.FeriadosRecessos;
using SGIAA.Application.Identity;
using SGIAA.Application.Instrutores;
using SGIAA.Application.Modulos;
using SGIAA.Application.Options;
using SGIAA.Application.PeriodosLetivos;
using SGIAA.Application.Turmas;
using SGIAA.Infrastructure;
using SGIAA.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Infraestrutura (DbContext, repositórios e serviços)
builder.Services.AddInfrastructure(builder.Configuration);

// Aplicação
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICursoService, CursoService>();
builder.Services.AddScoped<IInstrutorService, InstrutorService>();
builder.Services.AddScoped<IInstrutorFormacaoService, InstrutorFormacaoService>();
builder.Services.AddScoped<IInstrutorCursoService, InstrutorCursoService>();
builder.Services.AddScoped<IInstrutorCertificacaoService, InstrutorCertificacaoService>();
builder.Services.AddScoped<IInstrutorExperienciaService, InstrutorExperienciaService>();
builder.Services.AddScoped<IInstrutorQualificacaoService, InstrutorQualificacaoService>();
builder.Services.AddScoped<IInstrutorDisponibilidadeService, InstrutorDisponibilidadeService>();
builder.Services.AddScoped<IInstrutorDisciplinaAptidaoService, InstrutorDisciplinaAptidaoService>();
builder.Services.AddScoped<IModuloService, ModuloService>();
builder.Services.AddScoped<IDisciplinaService, DisciplinaService>();
builder.Services.AddScoped<IDisciplinaSequenciaService, DisciplinaSequenciaService>();
builder.Services.AddScoped<IAmbienteService, AmbienteService>();
builder.Services.AddScoped<IRecursoService, RecursoService>();
builder.Services.AddScoped<IAmbienteRecursoService, AmbienteRecursoService>();
builder.Services.AddScoped<ITurmaService, TurmaService>();
builder.Services.AddScoped<ITurmaOcorrenciaService, TurmaOcorrenciaService>();
builder.Services.AddScoped<IPeriodoLetivoService, PeriodoLetivoService>();
builder.Services.AddScoped<IFeriadoRecessoService, FeriadoRecessoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IPerfilService, PerfilService>();
builder.Services.AddScoped<IPermissaoService, PermissaoService>();
builder.Services.AddScoped<IUsuarioPerfilService, UsuarioPerfilService>();
builder.Services.AddScoped<IPerfilPermissaoService, PerfilPermissaoService>();
builder.Services.AddScoped<IProgramacaoService, ProgramacaoService>();
builder.Services.AddScoped<IEncontroService, EncontroService>();
builder.Services.AddScoped<IAgendaService, AgendaService>();
builder.Services.AddScoped<ScheduleConflictValidator>();
builder.Services.AddScoped<ICalendarGenerationService, CalendarGenerationService>();
builder.Services.AddScoped<ICalendarReorganizationService, CalendarReorganizationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuditoriaConsultaService, AuditoriaConsultaService>();

// Autenticação JWT
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? new JwtOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

// Autorização por permissão (RBAC)
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddAuthorization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioContextoService, UsuarioContextoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Informe o token JWT obtido no login (sem o prefixo 'Bearer')"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks()
    .AddCheck<BancoDadosHealthCheck>("mysql");

// CORS
var origens = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("sgiaa", policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod();
        if (origens.Length > 0)
        {
            policy.WithOrigins(origens);
        }
        else
        {
            policy.AllowAnyOrigin();
        }
    });
});

var app = builder.Build();

// Comando de operação manual/pre-deploy: `dotnet SGIAA.Api.dll migrate [--seed]`.
// Aplica migrations pendentes e, com --seed, executa o seed inicial (permissões, perfis e admin).
if (args.Length > 0 && string.Equals(args[0], "migrate", StringComparison.OrdinalIgnoreCase))
{
    using var scopeMigracao = app.Services.CreateScope();
    var dbMigracao = scopeMigracao.ServiceProvider.GetRequiredService<SgiaaDbContext>();

    await dbMigracao.Database.MigrateAsync();

    if (args.Skip(1).Any(argumento => string.Equals(argumento, "--seed", StringComparison.OrdinalIgnoreCase)))
    {
        var usuariosAdicionais = app.Configuration
            .GetSection("Seed:AdditionalUsers")
            .Get<List<SeedUser>>() ?? [];
        await DatabaseSeeder.SeedAsync(
            scopeMigracao.ServiceProvider,
            app.Configuration["Seed:AdminEmail"],
            app.Configuration["Seed:AdminPassword"],
            usuariosAdicionais);
    }

    return;
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "SGIAA API";
        options.InjectStylesheet("/swagger-ui/sgiaa.css");
    });

    // Inicialização do banco (somente desenvolvimento; produção usa estratégia controlada)
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SgiaaDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

    try
    {
        await db.Database.MigrateAsync();
        var usuariosAdicionais = app.Configuration
            .GetSection("Seed:AdditionalUsers")
            .Get<List<SeedUser>>() ?? [];
        await DatabaseSeeder.SeedAsync(
            scope.ServiceProvider,
            app.Configuration["Seed:AdminEmail"],
            app.Configuration["Seed:AdminPassword"],
            usuariosAdicionais);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Não foi possível inicializar o banco de dados. Verifique a conexão MySQL.");
    }
}

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("sgiaa");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

/// <summary>Exposto para testes de integração via WebApplicationFactory.</summary>
public partial class Program;
