using SGIAA.Domain.Academico;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Modulos.Dtos;

public record CriarModuloRequest(int CursoId, string Nome, int Ordem, string? Descricao = null);

public record AtualizarModuloRequest(string Nome, int Ordem, string? Descricao = null);

public record ModuloResponse(int Id, int CursoId, string Nome, string? Descricao, int Ordem, StatusAtivo Situacao)
{
    public static ModuloResponse De(Modulo modulo) => new(
        modulo.Id, modulo.CursoId, modulo.Nome, modulo.Descricao, modulo.Ordem, modulo.Situacao);
}
