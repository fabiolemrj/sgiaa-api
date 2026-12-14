using System.Linq.Expressions;
using SGIAA.Application.Contracts.Identity;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Exceptions;
using SGIAA.Application.Identity;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Domain.Common;
using SGIAA.Domain.Identity;

namespace SGIAA.Application.Tests;

public class UsuarioServiceTests
{
    private sealed class FakeUsuarioRepository : IRepository<Usuario>
    {
        private readonly Dictionary<int, Usuario> _usuarios = [];
        private int _nextId = 1;

        public Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_usuarios.GetValueOrDefault(id));

        public Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Usuario>>(_usuarios.Values.ToList());

        public Task<IReadOnlyList<Usuario>> ListarAsync(Expression<Func<Usuario, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Usuario>>(_usuarios.Values.Where(predicate.Compile()).ToList());

        public Task<Usuario> AdicionarAsync(Usuario entity, CancellationToken ct = default)
        {
            SetId(entity, _nextId);
            _usuarios[_nextId] = entity;
            _nextId++;
            return Task.FromResult(entity);
        }

        public Task AdicionarVariosAsync(IEnumerable<Usuario> entities, CancellationToken ct = default)
        {
            foreach (var entity in entities)
            {
                SetId(entity, _nextId);
                _usuarios[_nextId] = entity;
                _nextId++;
            }

            return Task.CompletedTask;
        }

        public Task RemoverAsync(Usuario entity, CancellationToken ct = default)
        {
            _usuarios.Remove(entity.Id);
            return Task.CompletedTask;
        }

        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;

        private static void SetId(BaseEntity entity, int id)
            => typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, id);
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string senha) => $"hash:{senha}";

        public bool Verificar(string senha, string hash) => hash == $"hash:{senha}";
    }

    private static UsuarioService CriarServico(FakeUsuarioRepository repository)
        => new(repository, new FakePasswordHasher());

    [Fact]
    public async Task Criar_DeveNormalizarEmailEHashearSenha()
    {
        var repository = new FakeUsuarioRepository();
        var servico = CriarServico(repository);

        var resultado = await servico.CriarAsync(new CriarUsuarioRequest("João", "  JOÃO@Exemplo.com  ", "segredo"));

        Assert.Equal("joão@exemplo.com", resultado.Email);
        Assert.True(resultado.Ativo);

        var salvo = await repository.ObterPorIdAsync(resultado.Id);
        Assert.NotNull(salvo);
        Assert.Equal("hash:segredo", salvo!.PasswordHash);
    }

    [Fact]
    public async Task Criar_EmailDuplicado_LancaConflito()
    {
        var repository = new FakeUsuarioRepository();
        await CriarServico(repository).CriarAsync(new CriarUsuarioRequest("João", "joao@teste.com", "senha"));

        var servico = CriarServico(repository);

        await Assert.ThrowsAsync<ConflitoException>(
            () => servico.CriarAsync(new CriarUsuarioRequest("Outro", "JOAO@teste.com", "senha")));
    }

    [Fact]
    public async Task Atualizar_UsuarioInexistente_LancaNaoEncontrado()
    {
        var servico = CriarServico(new FakeUsuarioRepository());

        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => servico.AtualizarAsync(99, new AtualizarUsuarioRequest("Nome", "a@b.com")));
    }
}
