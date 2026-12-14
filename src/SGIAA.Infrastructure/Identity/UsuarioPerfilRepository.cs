using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Domain.Identity;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Identity;

public class UsuarioPerfilRepository : IUsuarioPerfilRepository
{
    private readonly SgiaaDbContext _db;

    public UsuarioPerfilRepository(SgiaaDbContext db) => _db = db;

    public async Task<IReadOnlyList<Perfil>> ListarPerfisAsync(int usuarioId, CancellationToken ct = default)
        => await _db.UsuarioPerfis
            .AsNoTracking()
            .Where(up => up.UsuarioId == usuarioId)
            .Select(up => up.Perfil)
            .ToListAsync(ct);

    public Task<bool> UsuarioExisteAsync(int usuarioId, CancellationToken ct = default)
        => _db.Usuarios.AnyAsync(u => u.Id == usuarioId, ct);

    public Task<bool> PerfilExisteAsync(int perfilId, CancellationToken ct = default)
        => _db.Perfis.AnyAsync(p => p.Id == perfilId, ct);

    public async Task VincularAsync(int usuarioId, int perfilId, CancellationToken ct = default)
    {
        if (await _db.UsuarioPerfis.AnyAsync(up => up.UsuarioId == usuarioId && up.PerfilId == perfilId, ct))
        {
            return;
        }

        _db.UsuarioPerfis.Add(new UsuarioPerfil(usuarioId, perfilId));
        await _db.SaveChangesAsync(ct);
    }

    public async Task DesvincularAsync(int usuarioId, int perfilId, CancellationToken ct = default)
    {
        var vinculo = await _db.UsuarioPerfis
            .FirstOrDefaultAsync(up => up.UsuarioId == usuarioId && up.PerfilId == perfilId, ct);

        if (vinculo is null)
        {
            return;
        }

        _db.UsuarioPerfis.Remove(vinculo);
        await _db.SaveChangesAsync(ct);
    }
}
