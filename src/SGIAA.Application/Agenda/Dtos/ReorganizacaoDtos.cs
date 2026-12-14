namespace SGIAA.Application.Agenda.Dtos;

public record PreviaReorganizacaoResponse(
    bool Completa,
    List<EncontroResponse> EncontrosRemovidos,
    List<PreviaEncontroItem> EncontrosCriados,
    int EncontrosRealizadosPreservados,
    List<string> Avisos,
    List<string> Erros);

public record ConfirmacaoReorganizacaoResponse(int ProgramacaoId, int EncontrosRemovidos, int EncontrosCriados);
