using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Identity;

namespace SGIAA.Application.Identity;

public class PerfilService : IPerfilService
{
    private readonly IRepository<Perfil> _perfis;

    public PerfilService(IRepository<Perfil> perfis) => _perfis = perfis;

    public async Task<IReadOnlyList<PerfilResponse>> ListarAsync(CancellationToken ct = default)
        => (await _perfis.ListarAsync(ct)).Select(PerfilResponse.De).ToList();

    public async Task<PerfilResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var perfil = await _perfis.ObterPorIdAsync(id, ct);
        return perfil is null ? null : PerfilResponse.De(perfil);
    }

    public async Task<PerfilResponse> CriarAsync(CriarPerfilRequest request, CancellationToken ct = default)
    {
        var perfil = new Perfil(request.Nome, request.Descricao);
        await _perfis.AdicionarAsync(perfil, ct);
        return PerfilResponse.De(perfil);
    }

    public async Task AtualizarAsync(int id, AtualizarPerfilRequest request, CancellationToken ct = default)
    {
        var perfil = await _perfis.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Perfil");

        perfil.Atualizar(request.Nome, request.Descricao);
        await _perfis.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int id, CancellationToken ct = default)
    {
        var perfil = await _perfis.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Perfil");

        await _perfis.RemoverAsync(perfil, ct);
    }
}
