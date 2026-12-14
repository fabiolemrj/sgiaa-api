using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Domain.Authorization;
using SGIAA.Domain.Identity;

namespace SGIAA.Infrastructure.Persistence;

/// <summary>
/// Seed inicial de permissões, perfis e usuário administrador (desenvolvimento).
/// Idempotente: não duplica registros já existentes.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        string? adminEmail,
        string? adminPassword,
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
            Permissoes.AuditoriaConsultar
        };

        var permissoes = new List<Permissao>();
        foreach (var nome in nomesPermissoes)
        {
            var permissao = await db.Permissoes.FirstOrDefaultAsync(p => p.Nome == nome, ct);
            if (permissao is null)
            {
                permissao = new Permissao(nome);
                db.Permissoes.Add(permissao);
                await db.SaveChangesAsync(ct);
            }

            permissoes.Add(permissao);
        }

        var adminPerfil = await GarantirPerfilAsync(db, "Administrador", permissoes, ct);
        await GarantirPerfilAsync(db, "Coordenação", permissoes.Where(p => p.Nome != Permissoes.UsuariosAdministrar), ct);
        await GarantirPerfilAsync(db, "Consulta", Enumerable.Empty<Permissao>(), ct);

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var email = adminEmail.Trim().ToLowerInvariant();
            var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
            if (usuario is null)
            {
                usuario = new Usuario("Administrador", email, hasher.Hash(adminPassword));
                db.Usuarios.Add(usuario);
                await db.SaveChangesAsync(ct);

                db.UsuarioPerfis.Add(new UsuarioPerfil(usuario.Id, adminPerfil.Id));
                await db.SaveChangesAsync(ct);
            }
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
