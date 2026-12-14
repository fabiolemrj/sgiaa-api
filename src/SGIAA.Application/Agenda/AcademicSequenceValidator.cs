using SGIAA.Domain.Academico;

namespace SGIAA.Application.Agenda;

/// <summary>Valida uma ordem de disciplinas contra a sequência acadêmica obrigatória.</summary>
public static class AcademicSequenceValidator
{
    /// <summary>
    /// Retorna a lista de violações. A ordem personalizada não pode contrariar a
    /// sequência configurada (disciplinas com ordem menor devem aparecer antes).
    /// </summary>
    public static IReadOnlyList<string> Validar(
        IReadOnlyList<int> ordemDisciplinas,
        IReadOnlyList<DisciplinaSequencia> sequencias)
    {
        var erros = new List<string>();

        var posicao = new Dictionary<int, int>();
        for (var i = 0; i < ordemDisciplinas.Count; i++)
        {
            posicao[ordemDisciplinas[i]] = i;
        }

        var ordenadas = sequencias.OrderBy(s => s.Ordem).ToList();
        for (var i = 0; i < ordenadas.Count; i++)
        {
            for (var j = i + 1; j < ordenadas.Count; j++)
            {
                var antes = ordenadas[i].DisciplinaId;
                var depois = ordenadas[j].DisciplinaId;

                if (posicao.TryGetValue(antes, out var posAntes)
                    && posicao.TryGetValue(depois, out var posDepois)
                    && posAntes > posDepois)
                {
                    erros.Add($"A disciplina {antes} deve preceder a disciplina {depois} na ordem.");
                }
            }
        }

        return erros;
    }
}
