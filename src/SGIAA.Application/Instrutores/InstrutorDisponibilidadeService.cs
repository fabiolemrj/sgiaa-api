using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Instrutores;

public class InstrutorDisponibilidadeService : IInstrutorDisponibilidadeService
{
    private readonly IRepository<InstrutorDisponibilidade> _disponibilidades;

    public InstrutorDisponibilidadeService(IRepository<InstrutorDisponibilidade> disponibilidades) => _disponibilidades = disponibilidades;

    public async Task<IReadOnlyList<InstrutorDisponibilidadeResponse>> ListarAsync(int instrutorId, CancellationToken ct = default)
        => (await _disponibilidades.ListarAsync(x => x.InstrutorId == instrutorId, ct))
            .Select(InstrutorDisponibilidadeResponse.De).ToList();

    public async Task<InstrutorDisponibilidadeResponse?> ObterPorIdAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var disponibilidade = await _disponibilidades.ObterPorIdAsync(id, ct);
        return disponibilidade is null || disponibilidade.InstrutorId != instrutorId
            ? null
            : InstrutorDisponibilidadeResponse.De(disponibilidade);
    }

    public async Task<InstrutorDisponibilidadeResponse> CriarAsync(int instrutorId, CriarInstrutorDisponibilidadeRequest request, CancellationToken ct = default)
    {
        var disponibilidade = new InstrutorDisponibilidade(
            instrutorId, request.DiaSemana, request.PeriodoDia, request.HoraInicio, request.HoraFim);

        await _disponibilidades.AdicionarAsync(disponibilidade, ct);
        return InstrutorDisponibilidadeResponse.De(disponibilidade);
    }

    public async Task AtualizarAsync(int instrutorId, int id, AtualizarInstrutorDisponibilidadeRequest request, CancellationToken ct = default)
    {
        var disponibilidade = await _disponibilidades.ObterPorIdAsync(id, ct);
        if (disponibilidade is null || disponibilidade.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Disponibilidade");
        }

        disponibilidade.Atualizar(request.DiaSemana, request.PeriodoDia, request.HoraInicio, request.HoraFim);
        await _disponibilidades.SalvarAsync(ct);
    }

    public async Task RemoverAsync(int instrutorId, int id, CancellationToken ct = default)
    {
        var disponibilidade = await _disponibilidades.ObterPorIdAsync(id, ct);
        if (disponibilidade is null || disponibilidade.InstrutorId != instrutorId)
        {
            throw new NaoEncontradoException("Disponibilidade");
        }

        await _disponibilidades.RemoverAsync(disponibilidade, ct);
    }
}
