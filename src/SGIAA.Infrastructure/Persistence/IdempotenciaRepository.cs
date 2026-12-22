using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Domain.Common;

namespace SGIAA.Infrastructure.Persistence;

public class IdempotenciaRepository : IIdempotenciaRepository
{
    private readonly SgiaaDbContext _db;

    public IdempotenciaRepository(SgiaaDbContext db) => _db = db;

    public async Task<bool> RegistrarAsync(string chave, string endpoint, CancellationToken ct = default)
    {
        var existente = await _db.RequisicoesIdempotentes
            .AnyAsync(r => r.Chave == chave && r.Endpoint == endpoint, ct);
        if (existente)
        {
            return false;
        }

        var requisicao = new RequisicaoIdempotente(chave, endpoint);
        await _db.RequisicoesIdempotentes.AddAsync(requisicao, ct);

        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            _db.Entry(requisicao).State = EntityState.Detached;
            return false;
        }
    }
}
