using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Domain.Identity;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Identity;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly SgiaaDbContext _db;

    public UsuarioRepository(SgiaaDbContext db) => _db = db;

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default)
        => _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<string>> ObterPermissoesAsync(int usuarioId, CancellationToken ct = default)
    {
        return await _db.Usuarios
            .Where(u => u.Id == usuarioId)
            .SelectMany(u => u.Perfis)
            .SelectMany(up => up.Perfil.Permissoes)
            .Select(pp => pp.Permissao.Nome)
            .Distinct()
            .ToListAsync(ct);
    }

    public async Task AdicionarAsync(Usuario usuario, CancellationToken ct = default)
    {
        await _db.Usuarios.AddAsync(usuario, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task AdicionarRefreshTokenAsync(RefreshToken token, CancellationToken ct = default)
    {
        await _db.RefreshTokens.AddAsync(token, ct);
        await _db.SaveChangesAsync(ct);
    }

    public Task<RefreshToken?> ObterRefreshTokenAsync(string token, CancellationToken ct = default)
        => _db.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token, ct);
}
