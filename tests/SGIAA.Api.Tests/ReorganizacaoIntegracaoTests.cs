using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Auth.Dtos;
using SGIAA.Application.Cursos.Dtos;
using SGIAA.Application.Disciplinas.Dtos;
using SGIAA.Application.Modulos.Dtos;
using SGIAA.Application.Turmas.Dtos;
using SGIAA.Domain.Agenda;
using SGIAA.Domain.Enums;
using SGIAA.Infrastructure.Persistence;

namespace SGIAA.Api.Tests;

public class ReorganizacaoIntegracaoTests : IClassFixture<SgiaaApiFactory>, IDisposable
{
    private readonly SgiaaApiFactory _factory;

    public ReorganizacaoIntegracaoTests(SgiaaApiFactory factory) => _factory = factory;

    public void Dispose() => GC.SuppressFinalize(this);

    private sealed record Estrutura(int CursoId, int ModuloId, int DisciplinaAId, int DisciplinaBId, int TurmaId);

    private async Task<HttpClient> CriarClienteAdminAsync()
    {
        await _factory.EnsureInitializedAsync();
        var client = _factory.CreateClient();

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword));
        login.EnsureSuccessStatusCode();

        var token = await login.Content.ReadFromJsonAsync<TokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    private static async Task<int> LerIdAsync(HttpResponseMessage response)
    {
        using var documento = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return documento.RootElement.GetProperty("id").GetInt32();
    }

    private static async Task<int> CriarAsync(HttpClient client, string rota, object payload)
    {
        var response = await client.PostAsJsonAsync(rota, payload);
        Assert.True(response.StatusCode == HttpStatusCode.Created, $"POST {rota} retornou {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return await LerIdAsync(response);
    }

    private static async Task<Estrutura> CriarEstruturaAsync(HttpClient client, string prefixo)
    {
        var cursoId = await CriarAsync(client, "/api/v1/cursos",
            new CriarCursoRequest($"Curso {prefixo} {Guid.NewGuid():N}", 18, null));
        var moduloId = await CriarAsync(client, "/api/v1/modulos",
            new CriarModuloRequest(cursoId, $"Módulo {prefixo}", 1));
        var disciplinaAId = await CriarAsync(client, "/api/v1/disciplinas",
            new CriarDisciplinaRequest(moduloId, $"Disciplina A {prefixo}", 9, null, 180));
        var disciplinaBId = await CriarAsync(client, "/api/v1/disciplinas",
            new CriarDisciplinaRequest(moduloId, $"Disciplina B {prefixo}", 9, null, 180));

        await CriarAsync(client, $"/api/v1/cursos/{cursoId}/sequencias",
            new { disciplinaId = disciplinaAId, ordem = 1 });
        await CriarAsync(client, $"/api/v1/cursos/{cursoId}/sequencias",
            new { disciplinaId = disciplinaBId, ordem = 2 });

        var turmaId = await CriarAsync(client, "/api/v1/turmas",
            new CriarTurmaRequest($"T-{prefixo}-{Guid.NewGuid():N}"[..20], cursoId,
                new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), 20));

        return new Estrutura(cursoId, moduloId, disciplinaAId, disciplinaBId, turmaId);
    }

    private static async Task<int> CriarProgramacaoAsync(
        HttpClient client,
        Estrutura estrutura,
        int disciplinaId,
        DateOnly dataInicial)
    {
        var response = await client.PostAsJsonAsync("/api/v1/programacoes",
            new CriarProgramacaoRequest(
                estrutura.CursoId,
                estrutura.ModuloId,
                disciplinaId,
                estrutura.TurmaId,
                null,
                null,
                dataInicial,
                dataInicial.AddDays(60),
                [DiaSemana.Terca, DiaSemana.Quinta],
                new TimeOnly(19, 0),
                new TimeOnly(22, 0)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await LerIdAsync(response);
    }

    private static async Task ConfirmarGeracaoAsync(HttpClient client, int programacaoId)
    {
        var previa = await client.PostAsync($"/api/v1/programacoes/{programacaoId}/gerar-previa", null);
        Assert.Equal(HttpStatusCode.OK, previa.StatusCode);

        var confirmar = await client.PostAsync($"/api/v1/programacoes/{programacaoId}/confirmar-geracao", null);
        Assert.Equal(HttpStatusCode.OK, confirmar.StatusCode);
    }

    private static async Task<List<EncontroResponse>> ListarEncontrosAsync(HttpClient client, int programacaoId)
        => (await client.GetFromJsonAsync<List<EncontroResponse>>($"/api/v1/encontros?programacaoId={programacaoId}"))!;

    private async Task<List<Encontro>> EncontrosDoBancoAsync(int programacaoId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SgiaaDbContext>();
        return await db.Encontros.AsNoTracking()
            .Where(e => e.ProgramacaoId == programacaoId)
            .OrderBy(e => e.Data).ThenBy(e => e.Id)
            .ToListAsync();
    }

    private async Task<int> HistoricosDoBancoAsync(int encontroId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SgiaaDbContext>();
        return await db.EncontroHistoricos.AsNoTracking().CountAsync(h => h.EncontroId == encontroId);
    }

    private async Task ExecutarSqlAsync(string sql)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SgiaaDbContext>();
        await db.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task PostCancelamentoAsync(HttpClient client, int encontroId)
    {
        var response = await client.PostAsJsonAsync(
            $"/api/v1/encontros/{encontroId}/situacao",
            new AlterarSituacaoRequest(SituacaoEncontro.Cancelada));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CancelarEncontroIntermediario_ReorganizaCadeiaEPreservaCancelado()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C1");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 3, 2));
        await ConfirmarGeracaoAsync(client, progA);
        var progB = await CriarProgramacaoAsync(client, e, e.DisciplinaBId, new DateOnly(2027, 3, 10));
        await ConfirmarGeracaoAsync(client, progB);

        var encontrosA = await ListarEncontrosAsync(client, progA);
        Assert.Equal(
            [new DateOnly(2027, 3, 2), new DateOnly(2027, 3, 4), new DateOnly(2027, 3, 9)],
            encontrosA.Select(x => x.Data).ToArray());

        var intermediario = encontrosA[1];
        await PostCancelamentoAsync(client, intermediario.Id);

        var encontrosADepois = await EncontrosDoBancoAsync(progA);
        var cancelado = Assert.Single(encontrosADepois, x => x.Id == intermediario.Id);
        Assert.Equal(SituacaoEncontro.Cancelada, cancelado.Situacao);
        Assert.Equal(1, await HistoricosDoBancoAsync(intermediario.Id));

        var ativosA = encontrosADepois
            .Where(x => x.Situacao != SituacaoEncontro.Cancelada)
            .OrderBy(x => x.Data).ToList();
        Assert.Equal(
            [new DateOnly(2027, 3, 2), new DateOnly(2027, 3, 9), new DateOnly(2027, 3, 11)],
            ativosA.Select(x => x.Data).ToArray());
        Assert.Equal(540, ativosA.Sum(x => x.DuracaoMinutos));
        Assert.DoesNotContain(ativosA, x => x.Data == new DateOnly(2027, 3, 4));

        var encontrosBDepois = await EncontrosDoBancoAsync(progB);
        Assert.Equal(
            [new DateOnly(2027, 3, 16), new DateOnly(2027, 3, 18), new DateOnly(2027, 3, 23)],
            encontrosBDepois.Select(x => x.Data).ToArray());
        Assert.All(encontrosBDepois, x => Assert.Equal(SituacaoEncontro.Programada, x.Situacao));
    }

    [Fact]
    public async Task CancelarUltimoEncontro_AntecipaDisciplinaSeguinte()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C2");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 4, 6));
        await ConfirmarGeracaoAsync(client, progA);
        var progB = await CriarProgramacaoAsync(client, e, e.DisciplinaBId, new DateOnly(2027, 4, 15));
        await ConfirmarGeracaoAsync(client, progB);

        var encontrosA = await ListarEncontrosAsync(client, progA);
        var ultimo = encontrosA[^1];
        Assert.Equal(new DateOnly(2027, 4, 13), ultimo.Data);

        await PostCancelamentoAsync(client, ultimo.Id);

        var ativosA = (await EncontrosDoBancoAsync(progA))
            .Where(x => x.Situacao != SituacaoEncontro.Cancelada)
            .OrderBy(x => x.Data).ToList();
        Assert.Equal(
            [new DateOnly(2027, 4, 6), new DateOnly(2027, 4, 8)],
            ativosA.Select(x => x.Data).ToArray());

        var encontrosB = await EncontrosDoBancoAsync(progB);
        Assert.Equal(
            [new DateOnly(2027, 4, 13), new DateOnly(2027, 4, 15), new DateOnly(2027, 4, 20)],
            encontrosB.Select(x => x.Data).ToArray());
    }

    [Fact]
    public async Task FalhaNaAtualizacaoDeEncontros_RollbackDesfazCancelamentoEReorganizacao()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C3");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 8, 3));
        await ConfirmarGeracaoAsync(client, progA);
        var progB = await CriarProgramacaoAsync(client, e, e.DisciplinaBId, new DateOnly(2027, 8, 11));
        await ConfirmarGeracaoAsync(client, progB);

        var encontrosAAntes = await EncontrosDoBancoAsync(progA);
        var encontrosBAntes = await EncontrosDoBancoAsync(progB);
        var intermediario = encontrosAAntes[1];

        await ExecutarSqlAsync(
            "CREATE TRIGGER falha_encontro_insert BEFORE INSERT ON encontro " +
            "BEGIN SELECT RAISE(ABORT, 'falha simulada de persistencia'); END;");

        try
        {
            var response = await client.PostAsJsonAsync(
                $"/api/v1/encontros/{intermediario.Id}/situacao",
                new AlterarSituacaoRequest(SituacaoEncontro.Cancelada));
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

            var encontrosADepois = await EncontrosDoBancoAsync(progA);
            Assert.Equal(encontrosAAntes.Count, encontrosADepois.Count);
            Assert.All(encontrosADepois, x => Assert.Equal(SituacaoEncontro.Programada, x.Situacao));
            Assert.Equal(encontrosAAntes.Select(x => x.Id), encontrosADepois.Select(x => x.Id));
            Assert.Equal(encontrosAAntes.Select(x => x.Data), encontrosADepois.Select(x => x.Data));
            Assert.Equal(0, await HistoricosDoBancoAsync(intermediario.Id));

            var encontrosBDepois = await EncontrosDoBancoAsync(progB);
            Assert.Equal(encontrosBAntes.Select(x => x.Id), encontrosBDepois.Select(x => x.Id));
            Assert.Equal(encontrosBAntes.Select(x => x.Data), encontrosBDepois.Select(x => x.Data));
        }
        finally
        {
            await ExecutarSqlAsync("DROP TRIGGER IF EXISTS falha_encontro_insert;");
        }
    }

    [Fact]
    public async Task FalhaNaAuditoria_RollbackDesfazCancelamentoEReorganizacao()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C4");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 9, 7));
        await ConfirmarGeracaoAsync(client, progA);
        var progB = await CriarProgramacaoAsync(client, e, e.DisciplinaBId, new DateOnly(2027, 9, 15));
        await ConfirmarGeracaoAsync(client, progB);

        var encontrosAAntes = await EncontrosDoBancoAsync(progA);
        var intermediario = encontrosAAntes[1];

        await ExecutarSqlAsync(
            "CREATE TRIGGER falha_auditoria BEFORE INSERT ON auditoria_evento " +
            "BEGIN SELECT RAISE(ABORT, 'falha simulada de auditoria'); END;");

        try
        {
            var response = await client.PostAsJsonAsync(
                $"/api/v1/encontros/{intermediario.Id}/situacao",
                new AlterarSituacaoRequest(SituacaoEncontro.Cancelada));
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

            var encontrosADepois = await EncontrosDoBancoAsync(progA);
            Assert.All(encontrosADepois, x => Assert.Equal(SituacaoEncontro.Programada, x.Situacao));
            Assert.Equal(encontrosAAntes.Select(x => x.Id), encontrosADepois.Select(x => x.Id));
            Assert.Equal(encontrosAAntes.Select(x => x.Data), encontrosADepois.Select(x => x.Data));
            Assert.Equal(0, await HistoricosDoBancoAsync(intermediario.Id));
        }
        finally
        {
            await ExecutarSqlAsync("DROP TRIGGER IF EXISTS falha_auditoria;");
        }
    }

    [Fact]
    public async Task ConfirmarReorganizacao_ChaveIdempotenciaRepetida_RetornaConflito()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C5");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 10, 5));
        await ConfirmarGeracaoAsync(client, progA);

        var chave = $"idem-{Guid.NewGuid():N}";

        async Task<HttpResponseMessage> EnviarAsync()
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"/api/v1/agenda/reorganizacoes/confirmar?programacaoId={progA}");
            request.Headers.Add("Idempotency-Key", chave);
            return await client.SendAsync(request);
        }

        using var primeira = await EnviarAsync();
        Assert.Equal(HttpStatusCode.OK, primeira.StatusCode);

        using var segunda = await EnviarAsync();
        Assert.Equal(HttpStatusCode.Conflict, segunda.StatusCode);

        var encontros = await EncontrosDoBancoAsync(progA);
        Assert.Equal(3, encontros.Count);
        Assert.Equal(3, encontros.Select(x => x.Data).Distinct().Count());
    }

    [Fact]
    public async Task GerarEncontros_DisciplinaSubsequenteAntesDoTerminoDaAnterior_RetornaConflito()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C6");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 5, 4));
        await ConfirmarGeracaoAsync(client, progA);

        // Início antes do término previsto da disciplina de ordem 1 (11/05/2027).
        var progB = await CriarProgramacaoAsync(client, e, e.DisciplinaBId, new DateOnly(2027, 5, 5));

        var previa = await client.PostAsync($"/api/v1/programacoes/{progB}/gerar-previa", null);
        var conteudo = await previa.Content.ReadFromJsonAsync<PreviaGeracaoResponse>();
        Assert.Contains(conteudo!.Erros, x => x.Contains("deve iniciar"));

        var confirmar = await client.PostAsync($"/api/v1/programacoes/{progB}/confirmar-geracao", null);
        Assert.Equal(HttpStatusCode.Conflict, confirmar.StatusCode);
        Assert.Empty(await EncontrosDoBancoAsync(progB));
    }

    [Fact]
    public async Task Programacao_VersaoDesatualizada_GeraConflitoDeConcorrencia()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C7");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 11, 2));
        await ConfirmarGeracaoAsync(client, progA);

        using var scopeAntigo = _factory.Services.CreateScope();
        var dbAntigo = scopeAntigo.ServiceProvider.GetRequiredService<SgiaaDbContext>();
        var programacaoAntiga = await dbAntigo.Programacoes.FirstAsync(p => p.Id == progA);

        using (var scopeNovo = _factory.Services.CreateScope())
        {
            var dbNovo = scopeNovo.ServiceProvider.GetRequiredService<SgiaaDbContext>();
            var programacao = await dbNovo.Programacoes.FirstAsync(p => p.Id == progA);
            programacao.MarcarReorganizada();
            await dbNovo.SaveChangesAsync();
        }

        programacaoAntiga.MarcarReorganizada();
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => dbAntigo.SaveChangesAsync());
    }

    [Fact]
    public async Task RemanejarEncontro_FixaDataERemanjaDisciplinasPosteriores()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C8");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 4, 6));
        await ConfirmarGeracaoAsync(client, progA);
        var progB = await CriarProgramacaoAsync(client, e, e.DisciplinaBId, new DateOnly(2027, 4, 15));
        await ConfirmarGeracaoAsync(client, progB);

        var encontrosA = await EncontrosDoBancoAsync(progA);
        var ultimoA = encontrosA[^1];
        Assert.Equal(new DateOnly(2027, 4, 13), ultimoA.Data);

        // Move o último encontro da disciplina A para 20/04, invadindo o período da disciplina B.
        var remanejar = await client.PutAsJsonAsync(
            $"/api/v1/encontros/{ultimoA.Id}",
            new AtualizarEncontroRequest(
                new DateOnly(2027, 4, 20),
                new TimeOnly(19, 0),
                new TimeOnly(22, 0)));
        Assert.Equal(HttpStatusCode.NoContent, remanejar.StatusCode);

        var encontrosADepois = await EncontrosDoBancoAsync(progA);
        Assert.Equal(
            [new DateOnly(2027, 4, 6), new DateOnly(2027, 4, 8), new DateOnly(2027, 4, 20)],
            encontrosADepois.Select(x => x.Data).ToArray());
        var fixado = Assert.Single(encontrosADepois, x => x.Fixo);
        Assert.Equal(ultimoA.Id, fixado.Id);
        Assert.Equal(new DateOnly(2027, 4, 20), fixado.Data);

        var encontrosBDepois = await EncontrosDoBancoAsync(progB);
        Assert.Equal(
            [new DateOnly(2027, 4, 22), new DateOnly(2027, 4, 27), new DateOnly(2027, 4, 29)],
            encontrosBDepois.Select(x => x.Data).ToArray());
    }

    [Fact]
    public async Task RemanejarEncontroSobreOutroEncontro_RemanejaEncontroConflitante()
    {
        using var client = await CriarClienteAdminAsync();
        var e = await CriarEstruturaAsync(client, "C9");
        var progA = await CriarProgramacaoAsync(client, e, e.DisciplinaAId, new DateOnly(2027, 6, 1));
        await ConfirmarGeracaoAsync(client, progA);

        var encontrosA = await EncontrosDoBancoAsync(progA);
        Assert.Equal(
            [new DateOnly(2027, 6, 1), new DateOnly(2027, 6, 3), new DateOnly(2027, 6, 8)],
            encontrosA.Select(x => x.Data).ToArray());

        // Move o primeiro encontro para o mesmo horário do segundo (03/06).
        var remanejar = await client.PutAsJsonAsync(
            $"/api/v1/encontros/{encontrosA[0].Id}",
            new AtualizarEncontroRequest(
                new DateOnly(2027, 6, 3),
                new TimeOnly(19, 0),
                new TimeOnly(22, 0)));
        Assert.Equal(HttpStatusCode.NoContent, remanejar.StatusCode);

        var encontrosDepois = await EncontrosDoBancoAsync(progA);
        Assert.Equal(3, encontrosDepois.Count);
        Assert.Equal(
            [new DateOnly(2027, 6, 1), new DateOnly(2027, 6, 3), new DateOnly(2027, 6, 8)],
            encontrosDepois.Select(x => x.Data).ToArray());
        var fixado = Assert.Single(encontrosDepois, x => x.Fixo);
        Assert.Equal(encontrosA[0].Id, fixado.Id);
        Assert.Equal(new DateOnly(2027, 6, 3), fixado.Data);
        Assert.Equal(3, encontrosDepois.Select(x => (x.Data, x.HoraInicio)).Distinct().Count());
    }
}
