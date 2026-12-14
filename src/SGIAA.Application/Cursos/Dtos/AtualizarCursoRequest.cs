namespace SGIAA.Application.Cursos.Dtos;

public record AtualizarCursoRequest(string Nome, int CargaHorariaTotal, string? Descricao = null);
