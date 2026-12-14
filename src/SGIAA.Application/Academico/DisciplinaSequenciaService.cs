using SGIAA.Application.Academico.Dtos;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;

namespace SGIAA.Application.Academico;

public class DisciplinaSequenciaService : IDisciplinaSequenciaService
{
    private readonly IRepository<DisciplinaSequencia> _sequencias;

    public DisciplinaSequenciaService(IRepository<DisciplinaSequencia> sequencias) => _sequencias = sequencias;

    public async Task<IReadOnlyList<DisciplinaSequenciaResponse>> ListarAsync(int cursoId, CancellationToken ct = default)
        => (await _sequencias.ListarAsync(x => x.CursoId == cursoId, ct))
            .OrderBy(x => x.Ordem)
            .Select(DisciplinaSequenciaResponse.De)
            .ToList();

    public async Task<DisciplinaSequenciaResponse?> ObterPorIdAsync(int cursoId, int id, CancellationToken ct = default)
    {
        var sequencia = await _sequencias.ObterPorIdAsync(id, ct);
        return sequencia is null || sequencia.CursoId != cursoId ? null : DisciplinaSequenciaResponse.De(sequencia);
    }

    public async Task<DisciplinaSequenciaResponse> CriarAsync(int cursoId, CriarDisciplinaSequenciaRequest request, CancellationToken ct = default)
    {
        var sequencia = new DisciplinaSequencia(cursoId, request.DisciplinaId, request.Ordem);
        await _sequencias.AdicionarAsync(sequencia, ct);
        return DisciplinaSequenciaResponse.De(sequencia);
    }

    public async Task AtualizarAsync(int cursoId, int id, AtualizarDisciplinaSequenciaRequest request, CancellationToken ct = default)
    {
        var sequencia = await _sequencias.ObterPorIdAsync(id, ct);
        if (sequencia is null || sequencia.CursoId != cursoId)
        {
            throw new NaoEncontradoException("Sequência de disciplina");
        }

        sequencia.AlterarOrdem(request.Ordem);
        await _sequencias.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int cursoId, int id, CancellationToken ct = default)
    {
        var sequencia = await _sequencias.ObterPorIdAsync(id, ct);
        if (sequencia is null || sequencia.CursoId != cursoId)
        {
            throw new NaoEncontradoException("Sequência de disciplina");
        }

        await _sequencias.RemoverAsync(sequencia, ct);
    }
}
