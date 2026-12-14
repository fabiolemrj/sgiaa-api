using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Domain.Identity;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Identity;

public class PerfilPermissaoRepository : IPerfilPermissaoRepository
{
    private readonly SgiaaDbContext _db;

    public PerfilPermissaoRepository(SgiaaDbContext db) => _db = db;

    public async Task<IReadOnlyList<Permissao>> ListarPermissoesAsync(int perfilId, CancellationToken ct = default)
        => await _db.PerfilPermissoes
            .AsNoTracking()
            .Where(pp => pp.PerfilId == perfilId)
            .Select(pp => pp.Permissao)
            .ToListAsync(ct);

    public Task<bool> PerfilExisteAsync(int perfilId, CancellationToken ct = default)
        => _db.Perfis.AnyAsync(p => p.Id == perfilId, ct);

    public Task<bool> PermissaoExisteAsync(int permissaoId, CancellationToken ct = default)
        => _db.Permissoes.AnyAsync(p => p.Id == permissaoId, ct);

    public async Task VincularAsync(int perfilId, int permissaoId, CancellationToken ct = default)
    {
        if (await _db.PerfilPermissoes.AnyAsync(pp => pp.PerfilId == perfilId && pp.PermissaoId == permissaoId, ct))
        {
            return;
        }

        _db.PerfilPermissoes.Add(new PerfilPermissao(perfilId, permissaoId));
        await _db.SaveChangesAsync(ct);
    }

    public async Task DesvincularAsync(int perfilId, int permissaoId, CancellationToken ct = default)
    {
        var vinculo = await _db.PerfilPermissoes
            .FirstOrDefaultAsync(pp => pp.PerfilId == perfilId && pp.PermissaoId == permissaoId, ct);

        if (vinculo is null)
        {
            return;
        }

        _db.PerfilPermissoes.Remove(vinculo);
        await _db.SaveChangesAsync(ct);
    }
}
