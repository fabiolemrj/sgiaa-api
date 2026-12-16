using SGIAA.Application.Auditoria.Dtos;
using SGIAA.Application.Common;

namespace SGIAA.Application.Auditoria;

public interface IAuditoriaConsultaService
{
    Task<ResultadoPaginado<AuditoriaEventoResponse>> ListarAsync(
        ConsultarAuditoriaRequest request,
        CancellationToken ct = default);
}
