using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Domain.Authorization;
using SGIAA.Domain.Identity;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>Usuário adicional de seed (configuração <c>Seed:AdditionalUsers</c>).</summary>
public sealed class SeedUser
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string? Perfil { get; set; }
}

/// <summary>
/// Seed inicial de permissões, perfis e usuários (desenvolvimento).
/// Idempotente: não duplica registros já existentes.
/// </summary>
public static class DatabaseSeeder
{
    public static Task SeedAsync(
        IServiceProvider services,
        string? adminEmail,
        string? adminPassword,
        CancellationToken ct = default)
        => SeedAsync(services, adminEmail, adminPassword, [], ct);

    public static async Task SeedAsync(
        IServiceProvider services,
        string? adminEmail,
        string? adminPassword,
        IReadOnlyList<SeedUser> additionalUsers,
        CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SgiaaDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var nomesPermissoes = new[]
        {
            Permissoes.CalendarioReorganizarPeriodos,
            Permissoes.UsuariosAdministrar,
            Permissoes.InstrutorAptidaoAlterar,
            Permissoes.EmailEnviar,
            Permissoes.AuditoriaConsultar,
            Permissoes.RegistrosGerenciar
        };

        var permissoes = new List<Permissao>();
        foreach (var nome in nomesPermissoes)
        {
            var permissao = await db.Permissoes.FirstOrDefaultAsync(p => p.Nome == nome, ct);
            if (permissao is null)
            {
                var descricao = nome == Permissoes.RegistrosGerenciar
                    ? "Gerenciar registros do sistema (adicionar, editar e remover)."
                    : null;
                permissao = new Permissao(nome, descricao);
                db.Permissoes.Add(permissao);
                await db.SaveChangesAsync(ct);
            }

            permissoes.Add(permissao);
        }

        var adminPerfil = await GarantirPerfilAsync(db, "Administrador", permissoes, ct);
        var coordenacaoPerfil = await GarantirPerfilAsync(db, "Coordenação", permissoes.Where(p => p.Nome != Permissoes.UsuariosAdministrar), ct);
        var consultaPerfil = await GarantirPerfilAsync(db, "Consulta", Enumerable.Empty<Permissao>(), ct);

        var perfis = new Dictionary<string, Perfil>(StringComparer.OrdinalIgnoreCase)
        {
            [adminPerfil.Nome] = adminPerfil,
            [coordenacaoPerfil.Nome] = coordenacaoPerfil,
            [consultaPerfil.Nome] = consultaPerfil
        };

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            await GarantirUsuarioAsync(db, hasher, "Administrador", adminEmail, adminPassword, adminPerfil, ct);
        }

        foreach (var usuarioConfig in additionalUsers)
        {
            if (string.IsNullOrWhiteSpace(usuarioConfig.Email) || string.IsNullOrWhiteSpace(usuarioConfig.Senha))
            {
                continue;
            }

            var perfilEscolhido = !string.IsNullOrWhiteSpace(usuarioConfig.Perfil)
                && perfis.TryGetValue(usuarioConfig.Perfil.Trim(), out var perfilEncontrado)
                    ? perfilEncontrado
                    : consultaPerfil;

            var nome = string.IsNullOrWhiteSpace(usuarioConfig.Nome)
                ? usuarioConfig.Email.Trim().Split('@')[0]
                : usuarioConfig.Nome;

            await GarantirUsuarioAsync(db, hasher, nome, usuarioConfig.Email, usuarioConfig.Senha, perfilEscolhido, ct);
        }
    }

    private static async Task GarantirUsuarioAsync(
        SgiaaDbContext db,
        IPasswordHasher hasher,
        string nome,
        string emailInformado,
        string senha,
        Perfil perfil,
        CancellationToken ct)
    {
        var email = emailInformado.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
        if (usuario is null)
        {
            usuario = new Usuario(nome, email, hasher.Hash(senha));
            db.Usuarios.Add(usuario);
            await db.SaveChangesAsync(ct);
        }

        var vinculado = await db.UsuarioPerfis.AnyAsync(
            up => up.UsuarioId == usuario.Id && up.PerfilId == perfil.Id, ct);

        if (!vinculado)
        {
            db.UsuarioPerfis.Add(new UsuarioPerfil(usuario.Id, perfil.Id));
            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task<Perfil> GarantirPerfilAsync(
        SgiaaDbContext db,
        string nome,
        IEnumerable<Permissao> permissoes,
        CancellationToken ct)
    {
        var perfil = await db.Perfis.FirstOrDefaultAsync(p => p.Nome == nome, ct);
        if (perfil is null)
        {
            perfil = new Perfil(nome);
            db.Perfis.Add(perfil);
            await db.SaveChangesAsync(ct);
        }

        foreach (var permissao in permissoes)
        {
            var existe = await db.PerfilPermissoes.AnyAsync(
                pp => pp.PerfilId == perfil.Id && pp.PermissaoId == permissao.Id, ct);

            if (!existe)
            {
                db.PerfilPermissoes.Add(new PerfilPermissao(perfil.Id, permissao.Id));
            }
        }

        await db.SaveChangesAsync(ct);
        return perfil;
    }
}
