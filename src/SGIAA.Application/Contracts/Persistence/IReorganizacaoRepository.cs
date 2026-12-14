using SGIAA.Domain.Agenda;

namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Contrato de escrita para a reorganização do calendário (substituição transacional de encontros futuros).</summary>
public interface IReorganizacaoRepository
{
    Task<IReadOnlyList<Encontro>> ObterFuturosAsync(int programacaoId, CancellationToken ct = default);

    /// <summary>Remove os encontros futuros e adiciona os novos em uma única transação. Retorna a quantidade removida.</summary>
    Task<int> SubstituirFuturosAsync(int programacaoId, IReadOnlyList<Encontro> novos, CancellationToken ct = default);
}
