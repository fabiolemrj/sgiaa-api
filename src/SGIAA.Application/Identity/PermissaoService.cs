using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Identity;

namespace SGIAA.Application.Identity;

public class PermissaoService : IPermissaoService
{
    private readonly IRepository<Permissao> _permissoes;

    public PermissaoService(IRepository<Permissao> permissoes) => _permissoes = permissoes;

    public async Task<IReadOnlyList<PermissaoResponse>> ListarAsync(CancellationToken ct = default)
        => (await _permissoes.ListarAsync(ct)).Select(PermissaoResponse.De).ToList();
}
