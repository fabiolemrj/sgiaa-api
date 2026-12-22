using System.Linq.Expressions;
using SGIAA.Application.Contracts.Persistence;
using SGIAA.Application.Instrutores;
using SGIAA.Domain.Common;
using SGIAA.Domain.Enums;
using SGIAA.Domain.Instrutores;

namespace SGIAA.Application.Tests;

public class InstrutorServiceTests
{
    private sealed class FakeRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly Dictionary<int, T> _items = [];
        private int _nextId = 1;

        public T Adicionar(T entity)
        {
            typeof(BaseEntity).GetProperty("Id")!.SetValue(entity, _nextId);
            _items[_nextId] = entity;
            _nextId++;
            return entity;
        }

        public Task<T?> ObterPorIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_items.GetValueOrDefault(id));

        public Task<IReadOnlyList<T>> ListarAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<T>>(_items.Values.ToList());

        public Task<IReadOnlyList<T>> ListarAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<T>>(_items.Values.Where(predicate.Compile()).ToList());

        public Task<T> AdicionarAsync(T entity, CancellationToken ct = default)
            => Task.FromResult(Adicionar(entity));

        public Task AdicionarVariosAsync(IEnumerable<T> entities, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task RemoverAsync(T entity, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task SalvarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }

    [Fact]
    public async Task ListarAptosPorDisciplina_RetornaSomenteAtivosAptosDaDisciplina()
    {
        var instrutores = new FakeRepository<Instrutor>();
        var joao = instrutores.Adicionar(new Instrutor("João"));
        var maria = instrutores.Adicionar(new Instrutor("Maria"));
        var ana = instrutores.Adicionar(new Instrutor("Ana"));
        var carlos = instrutores.Adicionar(new Instrutor("Carlos"));
        carlos.Inativar();

        var aptidoes = new FakeRepository<InstrutorDisciplinaAptidao>();
        var joaoApto = new InstrutorDisciplinaAptidao(joao.Id, 10);
        joaoApto.Avaliar(StatusAptidao.Apto);
        aptidoes.Adicionar(joaoApto);

        var mariaPendente = new InstrutorDisciplinaAptidao(maria.Id, 10);
        aptidoes.Adicionar(mariaPendente);

        var anaApto = new InstrutorDisciplinaAptidao(ana.Id, 10);
        anaApto.Avaliar(StatusAptidao.Apto);
        aptidoes.Adicionar(anaApto);

        var carlosApto = new InstrutorDisciplinaAptidao(carlos.Id, 10);
        carlosApto.Avaliar(StatusAptidao.Apto);
        aptidoes.Adicionar(carlosApto);

        var joaoOutraDisciplina = new InstrutorDisciplinaAptidao(joao.Id, 11);
        joaoOutraDisciplina.Avaliar(StatusAptidao.NaoApto);
        aptidoes.Adicionar(joaoOutraDisciplina);

        var service = new InstrutorService(instrutores, aptidoes);

        var resultado = await service.ListarAptosPorDisciplinaAsync(10);

        Assert.Equal(["Ana", "João"], resultado.Select(i => i.NomeCompleto));
        Assert.All(resultado, i => Assert.Equal([10], i.DisciplinasAptas));
    }

    [Fact]
    public async Task Listar_IncluiDisciplinasAptasDeCadaInstrutor()
    {
        var instrutores = new FakeRepository<Instrutor>();
        var joao = instrutores.Adicionar(new Instrutor("João"));
        var maria = instrutores.Adicionar(new Instrutor("Maria"));

        var aptidoes = new FakeRepository<InstrutorDisciplinaAptidao>();
        var joaoDisciplina10 = new InstrutorDisciplinaAptidao(joao.Id, 10);
        joaoDisciplina10.Avaliar(StatusAptidao.Apto);
        aptidoes.Adicionar(joaoDisciplina10);

        var joaoDisciplina12 = new InstrutorDisciplinaAptidao(joao.Id, 12);
        joaoDisciplina12.Avaliar(StatusAptidao.Apto);
        aptidoes.Adicionar(joaoDisciplina12);

        var joaoDisciplina13 = new InstrutorDisciplinaAptidao(joao.Id, 13);
        joaoDisciplina13.Avaliar(StatusAptidao.Pendente);
        aptidoes.Adicionar(joaoDisciplina13);

        var mariaDisciplina10 = new InstrutorDisciplinaAptidao(maria.Id, 10);
        mariaDisciplina10.Avaliar(StatusAptidao.NaoApto);
        aptidoes.Adicionar(mariaDisciplina10);

        var service = new InstrutorService(instrutores, aptidoes);

        var resultado = await service.ListarAsync();

        Assert.Equal([10, 12], resultado.Single(i => i.Id == joao.Id).DisciplinasAptas);
        Assert.Empty(resultado.Single(i => i.Id == maria.Id).DisciplinasAptas);
    }

    [Fact]
    public async Task ListarAptosPorDisciplina_SemAptos_RetornaListaVazia()
    {
        var instrutores = new FakeRepository<Instrutor>();
        instrutores.Adicionar(new Instrutor("João"));
        var aptidoes = new FakeRepository<InstrutorDisciplinaAptidao>();
        var service = new InstrutorService(instrutores, aptidoes);

        var resultado = await service.ListarAptosPorDisciplinaAsync(10);

        Assert.Empty(resultado);
    }
}
