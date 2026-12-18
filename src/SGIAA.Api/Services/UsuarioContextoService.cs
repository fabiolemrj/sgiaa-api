using System.Security.Claims;
using SGIAA.Application.Contracts.Identity;

namespace SGIAA.Api.Services;

/// <summary>Extrai o usuário autenticado do JWT (claim <c>sub</c>).</summary>
public class UsuarioContextoService : IUsuarioContextoService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioContextoService(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    public int? UsuarioId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user is null)
            {
                return null;
            }

            var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue("sub");

            return int.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? UsuarioNome
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user is null)
            {
                return null;
            }

            var nome = user.FindFirstValue(ClaimTypes.Name)
                ?? user.FindFirstValue("name");
            return string.IsNullOrWhiteSpace(nome) ? null : nome.Trim();
        }
    }
}
