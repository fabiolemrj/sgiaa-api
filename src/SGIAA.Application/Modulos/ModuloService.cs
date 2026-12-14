using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Modulos.Dtos;
using SGIAA.Domain.Academico;

namespace SGIAA.Application.Modulos;

public class ModuloService : IModuloService
{
    private readonly IRepository<Modulo> _modulos;

    public ModuloService(IRepository<Modulo> modulos) => _modulos = modulos;

    public async Task<ModuloResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var modulo = await _modulos.ObterPorIdAsync(id, ct);
        return modulo is null ? null : ModuloResponse.De(modulo);
    }

    public async Task<IReadOnlyList<ModuloResponse>> ListarAsync(CancellationToken ct = default)
        => (await _modulos.ListarAsync(ct)).Select(ModuloResponse.De).ToList();

    public async Task<ModuloResponse> CriarAsync(CriarModuloRequest request, CancellationToken ct = default)
    {
        var modulo = new Modulo(request.CursoId, request.Nome, request.Ordem, request.Descricao);
        await _modulos.AdicionarAsync(modulo, ct);
        return ModuloResponse.De(modulo);
    }

    public async Task AtualizarAsync(int id, AtualizarModuloRequest request, CancellationToken ct = default)
    {
        var modulo = await _modulos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Módulo");

        modulo.Atualizar(request.Nome, request.Descricao, request.Ordem);
        await _modulos.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var modulo = await _modulos.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Módulo");

        modulo.Inativar();
        await _modulos.SalvarAsync(ct);
    }
}
