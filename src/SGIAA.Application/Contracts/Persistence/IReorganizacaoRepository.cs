using SGIAA.Domain.Agenda;

namespace SGIAA.Application.Contracts.Persistence;

/// <summary>Resultado da substituição dos encontros futuros de uma programação.</summary>
public record ResultadoSubstituicaoEncontros(
    int Atualizados,
    int Criados,
    int Removidos,
    int CanceladosPreservados,
    int FixadosPreservados = 0);

/// <summary>Contrato de escrita para a reorganização do calendário.</summary>
public interface IReorganizacaoRepository
{
    /// <summary>Encontros futuros ainda planejáveis (exclui realizados e cancelados).</summary>
    Task<IReadOnlyList<Encontro>> ObterFuturosAsync(int programacaoId, CancellationToken ct = default);

    /// <summary>
    /// Reposiciona os encontros planejáveis da programação conforme a nova grade, preservando
    /// encontros realizados e cancelados (com seus históricos).
    /// </summary>
    Task<ResultadoSubstituicaoEncontros> SubstituirFuturosAsync(
        int programacaoId,
        IReadOnlyList<Encontro> novos,
        int? usuarioId = null,
        CancellationToken ct = default);
}
