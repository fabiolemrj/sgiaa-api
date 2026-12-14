using SGIAA.Application.Identity.Dtos;

namespace SGIAA.Application.Identity;

public interface IPermissaoService
{
    Task<IReadOnlyList<PermissaoResponse>> ListarAsync(CancellationToken ct = default);
}
