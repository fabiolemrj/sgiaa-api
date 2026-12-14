using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Identity;

namespace SGIAA.Application.Identity;

public class UsuarioService : IUsuarioService
{
    private readonly IRepository<Usuario> _usuarios;
    private readonly IPasswordHasher _hasher;

    public UsuarioService(IRepository<Usuario> usuarios, IPasswordHasher hasher)
    {
        _usuarios = usuarios;
        _hasher = hasher;
    }

    public async Task<IReadOnlyList<UsuarioResponse>> ListarAsync(CancellationToken ct = default)
        => (await _usuarios.ListarAsync(ct)).Select(UsuarioResponse.De).ToList();

    public async Task<UsuarioResponse?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(id, ct);
        return usuario is null ? null : UsuarioResponse.De(usuario);
    }

    public async Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        await GarantirEmailDisponivelAsync(email, ct);

        var usuario = new Usuario(request.Nome, request.Email, _hasher.Hash(request.Senha));
        await _usuarios.AdicionarAsync(usuario, ct);
        return UsuarioResponse.De(usuario);
    }

    public async Task AtualizarAsync(int id, AtualizarUsuarioRequest request, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Usuário");

        var email = request.Email.Trim().ToLowerInvariant();
        var existente = await _usuarios.ListarAsync(u => u.Email == email && u.Id != id, ct);
        if (existente.Count > 0)
        {
            throw new ConflitoException($"Já existe um usuário com o e-mail '{email}'.");
        }

        usuario.Atualizar(request.Nome, request.Email);
        await _usuarios.SalvarAsync(ct);
    }

    public async Task TrocarSenhaAsync(int id, TrocarSenhaRequest request, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Usuário");

        usuario.AtualizarSenha(_hasher.Hash(request.NovaSenha));
        await _usuarios.SalvarAsync(ct);
    }

    public async Task AtivarAsync(int id, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Usuário");

        usuario.Ativar();
        await _usuarios.SalvarAsync(ct);
    }

    public async Task InativarAsync(int id, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(id, ct)
            ?? throw new NaoEncontradoException("Usuário");

        usuario.Inativar();
        await _usuarios.SalvarAsync(ct);
    }

    private async Task GarantirEmailDisponivelAsync(string email, CancellationToken ct)
    {
        var existente = await _usuarios.ListarAsync(u => u.Email == email, ct);
        if (existente.Count > 0)
        {
            throw new ConflitoException($"Já existe um usuário com o e-mail '{email}'.");
        }
    }
}
