using System.Linq.Expressions;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Cursos;
using SGIAA.Application.Cursos.Dtos;
using SGIAA.Application.Exceptions;
using SGIAA.Domain.Academico;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;

namespace SGIAA.Application.Tests;

public class CursoServiceTests
{
    private sealed class FakeCursoRepository : IRepository<Curso>
    {
        private readonly Dictionary<int, Curso> _cursos = [];
        private int _nextId = 1;

        public Task<Curso?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_cursos.GetValueOrDefault(id));

        public Task<IReadOnlyList<Curso>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Curso>>(_cursos.Values.ToList());

        public Task<IReadOnlyList<Curso>> ListarAsync(Expression<Func<Curso, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Curso>>(_cursos.Values.Where(predicate.Compile()).ToList());

        public Task<Curso> AdicionarAsync(Curso entity, CancellationToken ct = default)
        {
            SetId(entity, _nextId);
            _cursos[_nextId] = entity;
            _nextId++;
            return Task.FromResult(entity);
        }

        public Task AdicionarVariosAsync(IEnumerable<Curso> entities, CancellationToken ct = default)
        {
            foreach (var entity in entities)
            {
                SetId(entity, _nextId);
                _cursos[_nextId] = entity;
                _nextId++;
            }

            return Task.CompletedTask;
        }

        public Task RemoverAsync(Curso entity, CancellationToken ct = default)
        {
            _cursos.Remove(entity.Id);
            return Task.CompletedTask;
        }

        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;

        private static void SetId(BaseEntity entity, int id)
            => typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, id);
    }

    private static CursoService CriarServico(FakeCursoRepository repository) => new(repository);

    [Fact]
    public async Task Criar_DeveNormalizarNome()
    {
        var servico = CriarServico(new FakeCursoRepository());

        var resultado = await servico.CriarAsync(new CriarCursoRequest("  Sistemas  ", 120, "desc"));

        Assert.Equal("Sistemas", resultado.Nome);
        Assert.Equal(120, resultado.CargaHorariaTotal);
        Assert.Equal(StatusAtivo.Ativo, resultado.Situacao);
    }

    [Fact]
    public async Task ObterPorId_Inexistente_RetornaNull()
    {
        var servico = CriarServico(new FakeCursoRepository());

        var resultado = await servico.ObterPorIdAsync(99);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task Listar_Vazio_RetornaListaVazia()
    {
        var servico = CriarServico(new FakeCursoRepository());

        var resultado = await servico.ListarAsync();

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task Atualizar_Inexistente_LancaNaoEncontrado()
    {
        var servico = CriarServico(new FakeCursoRepository());

        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => servico.AtualizarAsync(99, new AtualizarCursoRequest("X", 10)));
    }

    [Fact]
    public async Task Inativar_Inexistente_LancaNaoEncontrado()
    {
        var servico = CriarServico(new FakeCursoRepository());

        await Assert.ThrowsAsync<NaoEncontradoException>(() => servico.InativarAsync(99));
    }
}
