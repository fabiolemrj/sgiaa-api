namespace SGIAA.Application.Agenda.Dtos;

public record PreviaReorganizacaoProgramacao(
    int ProgramacaoId,
    int DisciplinaId,
    bool Completa,
    List<EncontroResponse> EncontrosReorganizados,
    List<PreviaEncontroItem> EncontrosCriados,
    int EncontrosRealizadosPreservados,
    int EncontrosCanceladosPreservados,
    DateOnly DataInicial,
    DateOnly DataFinal,
    List<string> Avisos,
    List<string> Erros,
    int EncontrosFixadosPreservados = 0);

public record PreviaReorganizacaoResponse(
    bool Completa,
    List<PreviaReorganizacaoProgramacao> Programacoes,
    List<string> Erros);

public record ReorganizacaoProgramacaoResultado(
    int ProgramacaoId,
    int DisciplinaId,
    int EncontrosReorganizados,
    int EncontrosCriados,
    int EncontrosCanceladosPreservados,
    DateOnly DataInicial,
    DateOnly DataFinal,
    int EncontrosFixadosPreservados = 0);

public record ResultadoReorganizacaoCadeia(List<ReorganizacaoProgramacaoResultado> Programacoes);

public record ConfirmacaoReorganizacaoResponse(
    int ProgramacaoId,
    List<ReorganizacaoProgramacaoResultado> Programacoes);
