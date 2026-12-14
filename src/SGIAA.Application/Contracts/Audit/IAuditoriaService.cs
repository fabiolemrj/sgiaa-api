using SGIAA.Domain.Audit;

namespace SGIAA.Application.Contracts.Audit;

public interface IAuditoriaService
{
    Task RegistrarAsync(AuditoriaEvento evento, CancellationToken ct = default);
}
