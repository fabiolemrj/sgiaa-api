using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorService : IInstrutorService
{
    private readonly IRepository<Instrutor> _instrutores;

    public InstrutorService(IRepository<Instrutor> instrutores) => _instrutores = instrutores;

    public async Task<InstrutorResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var instrutor = await _instrutores.ObterPorIdAsync(id, ct);
        return instrutor is null ? null : InstrutorResponse.De(instrutor);
    }

    public async Task<IReadOnlyList<InstrutorResponse>> ListarAsync(CancellationToken ct = default)
    {
        var instrutores = await _instrutores.ListarAsync(ct);
        return instrutores.Select(InstrutorResponse.De).ToList();
    }

    public async Task<InstrutorResponse> CriarAsync(CriarInstrutorRequest request, CancellationToken ct = default)
    {
        var instrutor = new Instrutor(
            request.NomeCompleto,
            request.TelefonePessoal,
            request.TelefoneAdicional,
            request.EmailPessoal,
            request.EmailCorporativo,
            request.Escolaridade,
            request.PossuiCertificacoes);

        await _instrutores.AdicionarAsync(instrutor, ct);
        return InstrutorResponse.De(instrutor);
    }

    public async Task AtualizarAsync(int id, AtualizarInstrutorRequest request, CancellationToken ct = default)
    {
        var instrutor = await _instrutores.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Instrutor");

        instrutor.Atualizar(
            request.NomeCompleto,
            request.TelefonePessoal,
            request.TelefoneAdicional,
            request.EmailPessoal,
            request.EmailCorporativo,
            request.Escolaridade,
            request.PossuiCertificacoes);

        await _instrutores.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var instrutor = await _instrutores.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Instrutor");

        instrutor.Inativar();
        await _instrutores.SalvarAsync(ct);
    }

    public async Task AtivarAsync(int id, CancellationToken ct = default)
    {
        var instrutor = await _instrutores.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Instrutor");

        instrutor.Ativar();
        await _instrutores.SalvarAsync(ct);
    }
}
