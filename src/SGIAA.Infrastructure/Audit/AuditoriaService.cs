using SGIAA.Application.Contracts.Audit;
using SGIAA.Domain.Audit;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Infrastructure.Audit;

public class AuditoriaService : IAuditoriaService
{
    private readonly SgiaaDbContext _db;

    public AuditoriaService(SgiaaDbContext db) => _db = db;

    public async Task RegistrarAsync(AuditoriaEvento evento, CancellationToken ct = default)
    {
        await _db.AuditoriaEventos.AddAsync(evento, ct);
        await _db.SaveChangesAsync(ct);
    }
}
