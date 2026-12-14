using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Disciplinas.Dtos;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;

namespace SGIAA.Application.Disciplinas;

public class DisciplinaService : IDisciplinaService
{
    private readonly IRepository<Disciplina> _disciplinas;

    public DisciplinaService(IRepository<Disciplina> disciplinas) => _disciplinas = disciplinas;

    public async Task<DisciplinaResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var disciplina = await _disciplinas.ObterPorIdAsync(id, ct);
        return disciplina is null ? null : DisciplinaResponse.De(disciplina);
    }

    public async Task<IReadOnlyList<DisciplinaResponse>> ListarAsync(CancellationToken ct = default)
        => (await _disciplinas.ListarAsync(ct)).Select(DisciplinaResponse.De).ToList();

    public async Task<DisciplinaResponse> CriarAsync(CriarDisciplinaRequest request, CancellationToken ct = default)
    {
        var disciplina = new Disciplina(
            request.ModuloId,
            request.Nome,
            request.CargaHoraria,
            request.Descricao,
            request.DuracaoPadraoMinutos,
            request.DuracaoEspecificaMinutos);

        await _disciplinas.AdicionarAsync(disciplina, ct);
        return DisciplinaResponse.De(disciplina);
    }

    public async Task AtualizarAsync(int id, AtualizarDisciplinaRequest request, CancellationToken ct = default)
    {
        var disciplina = await _disciplinas.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Disciplina");

        disciplina.Atualizar(
            request.Nome,
            request.Descricao,
            request.CargaHoraria,
            request.DuracaoPadraoMinutos,
            request.DuracaoEspecificaMinutos);

        await _disciplinas.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var disciplina = await _disciplinas.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Disciplina");

        disciplina.Inativar();
        await _disciplinas.SalvarAsync(ct);
    }
}
