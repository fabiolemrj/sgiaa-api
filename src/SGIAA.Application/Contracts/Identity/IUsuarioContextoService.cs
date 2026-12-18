namespace SGIAA.Application.Contracts.Identity;

/// <summary>Fornece o identificador do usuário autenticado na requisição, quando disponível.</summary>
public interface IUsuarioContextoService
{
    int? UsuarioId { get; }
    string? UsuarioNome { get; }
}
