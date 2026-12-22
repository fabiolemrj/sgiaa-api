using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorService : IInstrutorService
{
    private readonly IRepository<Instrutor> _instrutores;
    private readonly IRepository<InstrutorDisciplinaAptidao> _aptidoes;

    public InstrutorService(
        IRepository<Instrutor> instrutores,
        IRepository<InstrutorDisciplinaAptidao> aptidoes)
    {
        _instrutores = instrutores;
        _aptidoes = aptidoes;
    }

    public async Task<InstrutorResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var instrutor = await _instrutores.ObterPorIdAsync(id, ct);
        if (instrutor is null)
        {
            return null;
        }

        var respostas = await MapearComHabilitacoesAsync([instrutor], ct);
        return respostas[0];
    }

    public async Task<IReadOnlyList<InstrutorResponse>> ListarAsync(CancellationToken ct = default)
    {
        var instrutores = await _instrutores.ListarAsync(ct);
        return await MapearComHabilitacoesAsync(instrutores, ct);
    }

    public async Task<IReadOnlyList<InstrutorResponse>> ListarAptosPorDisciplinaAsync(
        int disciplinaId,
        CancellationToken ct = default)
    {
        var aptos = await _aptidoes.ListarAsync(
            a => a.DisciplinaId == disciplinaId && a.Status == StatusAptidao.Apto, ct);
        var ids = aptos.Select(a => a.InstrutorId).ToHashSet();

        var instrutores = await _instrutores.ListarAsync(i => i.Situacao == StatusAtivo.Ativo, ct);
        var selecionados = instrutores
            .Where(i => ids.Contains(i.Id))
            .OrderBy(i => i.NomeCompleto)
            .ToList();

        return await MapearComHabilitacoesAsync(selecionados, ct);
    }

    private async Task<IReadOnlyList<InstrutorResponse>> MapearComHabilitacoesAsync(
        IReadOnlyList<Instrutor> instrutores,
        CancellationToken ct)
    {
        if (instrutores.Count == 0)
        {
            return [];
        }

        var aptidoes = await _aptidoes.ListarAsync(a => a.Status == StatusAptidao.Apto, ct);
        var porInstrutor = aptidoes
            .GroupBy(a => a.InstrutorId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<int>)g.Select(a => a.DisciplinaId).OrderBy(d => d).ToList());

        return instrutores
            .Select(i => InstrutorResponse.De(i, porInstrutor.GetValueOrDefault(i.Id, Array.Empty<int>())))
            .ToList();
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
