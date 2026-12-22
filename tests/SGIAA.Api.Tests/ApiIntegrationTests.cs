using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using SGIAA.Application.Agenda.Dtos;
using SGIAA.Application.Auth.Dtos;
using SGIAA.Application.Cursos.Dtos;
using SGIAA.Application.Disciplinas.Dtos;
using SGIAA.Application.Identity.Dtos;
using SGIAA.Application.Instrutores.Dtos;
using SGIAA.Application.Modulos.Dtos;
using SGIAA.Application.Turmas.Dtos;
using SGIAA.Domain.Enums;

namespace SGIAA.Api.Tests;

public class ApiIntegrationTests : IClassFixture<SgiaaApiFactory>
{
    private readonly SgiaaApiFactory _factory;

    public ApiIntegrationTests(SgiaaApiFactory factory) => _factory = factory;

    private async Task<HttpClient> CriarClienteAsync()
    {
        await _factory.EnsureInitializedAsync();
        return _factory.CreateClient();
    }

    private static StringContent Json(object payload)
        => new(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

    private async Task<string> LoginAsync(HttpClient client, string email, string senha)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, senha));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.AccessToken));
        return token.AccessToken;
    }

    private static void Autenticar(HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private static async Task<int> LerIdAsync(HttpResponseMessage response)
    {
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return documento.RootElement.GetProperty("id").GetInt32();
    }

    private async Task<int> CriarTurmaParaOcorrenciasAsync(
        HttpClient client,
        DateOnly dataInicio,
        DateOnly dataFim)
    {
        var criarCurso = await client.PostAsJsonAsync(
            "/api/v1/cursos",
            new CriarCursoRequest($"Curso ocorrências {Guid.NewGuid():N}", 40, null));
        Assert.Equal(HttpStatusCode.Created, criarCurso.StatusCode);
        var cursoId = await LerIdAsync(criarCurso);

        var criarTurma = await client.PostAsJsonAsync(
            "/api/v1/turmas",
            new CriarTurmaRequest(
                $"T-{Guid.NewGuid():N}",
                cursoId,
                dataInicio,
                dataFim,
                20));
        Assert.Equal(HttpStatusCode.Created, criarTurma.StatusCode);
        return await LerIdAsync(criarTurma);
    }

    private static async Task<int> CriarInstrutorAsync(HttpClient client, string nome)
    {
        var response = await client.PostAsJsonAsync(
            "/api/v1/instrutores",
            new CriarInstrutorRequest(nome));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await LerIdAsync(response);
    }

    private async Task<string> CriarTokenComPerfilAsync(HttpClient client, string perfilNome)
    {
        var adminToken = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, adminToken);

        var perfisResponse = await client.GetAsync("/api/v1/perfis");
        Assert.Equal(HttpStatusCode.OK, perfisResponse.StatusCode);
        var perfis = await perfisResponse.Content.ReadFromJsonAsync<List<PerfilResponse>>();
        Assert.NotNull(perfis);
        var perfil = Assert.Single(perfis!, p => p.Nome == perfilNome);

        var email = $"perfil-{Guid.NewGuid():N}@sgiaa.test";
        const string senha = "Senha@123";
        var criar = await client.PostAsJsonAsync(
            "/api/v1/usuarios",
            new CriarUsuarioRequest($"Usuário {perfilNome}", email, senha));
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        var usuario = await criar.Content.ReadFromJsonAsync<UsuarioResponse>();
        Assert.NotNull(usuario);

        var vincular = await client.PostAsJsonAsync(
            $"/api/v1/usuarios/{usuario!.Id}/perfis",
            new VincularPerfilRequest(perfil.Id));
        Assert.Equal(HttpStatusCode.NoContent, vincular.StatusCode);

        client.DefaultRequestHeaders.Authorization = null;
        return await LoginAsync(client, email, senha);
    }

    [Fact]
    public async Task Health_DeveRetornarHealthy()
    {
        using var client = await CriarClienteAsync();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task SistemaInformacoes_SemAutenticacao_RetornaDadosPublicosELicenca()
    {
        using var client = await CriarClienteAsync();

        var response = await client.GetAsync("/api/v1/sistema/informacoes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var raiz = documento.RootElement;

        Assert.Equal("SGIAA", raiz.GetProperty("nome").GetString());
        Assert.False(string.IsNullOrWhiteSpace(raiz.GetProperty("versaoApi").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(raiz.GetProperty("ambiente").GetString()));
        Assert.Equal("AGPL-3.0", raiz.GetProperty("licenca").GetProperty("identificador").GetString());
        Assert.Equal("Fabio Leite", raiz.GetProperty("direitosAutorais").GetProperty("titular").GetString());
        Assert.Contains("Fabio Leite", raiz.GetProperty("direitosAutorais").GetProperty("texto").GetString());
        Assert.NotEmpty(raiz.GetProperty("tecnologias").EnumerateArray());
    }

    [Fact]
    public async Task Login_ComCredenciaisValidas_RetornaTokens()
    {
        using var client = await CriarClienteAsync();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
        Assert.NotNull(token);
        Assert.False(string.IsNullOrWhiteSpace(token.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(token.RefreshToken));
        Assert.True(token.ExpiraEm > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_ComCredenciaisInvalidas_Retorna401()
    {
        using var client = await CriarClienteAsync();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(SgiaaApiFactory.AdminEmail, "senha-errada"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UsuarioAdicionalDeSeed_ComPerfilAdministrador_PodeAcessarAuditoria()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.ExtraUserEmail, SgiaaApiFactory.ExtraUserPassword);
        Autenticar(client, token);

        var response = await client.GetAsync("/api/v1/auditoria?tamanhoPagina=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Auditoria_SemAutenticacao_Retorna401()
    {
        using var client = await CriarClienteAsync();

        var response = await client.GetAsync("/api/v1/auditoria");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Auditoria_ComAdmin_ListaEventosPaginados()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var response = await client.GetAsync("/api/v1/auditoria?pagina=1&tamanhoPagina=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var raiz = documento.RootElement;

        Assert.Equal(1, raiz.GetProperty("pagina").GetInt32());
        Assert.Equal(10, raiz.GetProperty("tamanhoPagina").GetInt32());
        Assert.True(raiz.GetProperty("totalItens").GetInt32() >= 1);

        var itens = raiz.GetProperty("itens").EnumerateArray().ToList();
        Assert.NotEmpty(itens);
        Assert.Contains(itens, item =>
            item.GetProperty("modulo").GetString() == "Identidade"
            && item.GetProperty("operacao").GetString() == "Login");
    }

    [Fact]
    public async Task Auditoria_FiltroPorModulo_RetornaSomenteModuloSolicitado()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var response = await client.GetAsync("/api/v1/auditoria?modulo=Identidade&operacao=Login");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var itens = documento.RootElement.GetProperty("itens").EnumerateArray().ToList();

        Assert.NotEmpty(itens);
        Assert.All(itens, item =>
        {
            Assert.Equal("Identidade", item.GetProperty("modulo").GetString());
            Assert.Equal("Login", item.GetProperty("operacao").GetString());
        });
    }

    [Fact]
    public async Task Auditoria_ModuloInexistente_RetornaListaVazia()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var response = await client.GetAsync("/api/v1/auditoria?modulo=ModuloQueNaoExiste");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(0, documento.RootElement.GetProperty("totalItens").GetInt32());
        Assert.Equal(0, documento.RootElement.GetProperty("totalPaginas").GetInt32());
    }

    [Fact]
    public async Task Auditoria_PeriodoInvertido_Retorna400()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var response = await client.GetAsync(
            "/api/v1/auditoria?dataInicio=2026-02-01T00:00:00Z&dataFim=2026-01-01T00:00:00Z");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Dados inválidos", documento.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Usuario_SemPermissao_NaoAcessaAuditoria()
    {
        using var client = await CriarClienteAsync();
        var adminToken = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, adminToken);

        var email = $"consulta-{Guid.NewGuid():N}@sgiaa.test";
        const string senha = "Senha@123";
        var criar = await client.PostAsJsonAsync(
            "/api/v1/usuarios",
            new CriarUsuarioRequest("Usuário Consulta", email, senha));
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);

        client.DefaultRequestHeaders.Authorization = null;
        var tokenConsulta = await LoginAsync(client, email, senha);
        Autenticar(client, tokenConsulta);

        var auditoria = await client.GetAsync("/api/v1/auditoria");

        Assert.Equal(HttpStatusCode.Forbidden, auditoria.StatusCode);
    }

    [Fact]
    public async Task Perfis_ComoAdmin_RetornaPerfisIniciais()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var response = await client.GetAsync("/api/v1/perfis");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var documento = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var nomes = documento.RootElement.EnumerateArray()
            .Select(p => p.GetProperty("nome").GetString())
            .ToList();

        Assert.Contains("Administrador", nomes);
        Assert.Contains("Coordenação", nomes);
        Assert.Contains("Consulta", nomes);
    }

    [Fact]
    public async Task Cursos_AdminCriaELista()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var nome = $"Curso integração {Guid.NewGuid():N}";
        var criar = await client.PostAsJsonAsync(
            "/api/v1/cursos",
            new CriarCursoRequest(nome, 40, "Curso criado em teste de integração"));

        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        var criado = await criar.Content.ReadFromJsonAsync<CursoResponse>();
        Assert.NotNull(criado);
        Assert.Equal(nome, criado.Nome);

        var listar = await client.GetAsync("/api/v1/cursos");
        Assert.Equal(HttpStatusCode.OK, listar.StatusCode);
        using var documento = JsonDocument.Parse(await listar.Content.ReadAsStringAsync());
        Assert.Contains(documento.RootElement.EnumerateArray(), c =>
            c.GetProperty("id").GetInt32() == criado.Id
            && c.GetProperty("nome").GetString() == nome);
    }

    [Fact]
    public async Task PerfisIniciais_ConsultaSemPermissoesECoordenacaoComRegistrosGerenciar()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var perfis = await client.GetFromJsonAsync<List<PerfilResponse>>("/api/v1/perfis");
        Assert.NotNull(perfis);
        var consulta = Assert.Single(perfis!, p => p.Nome == "Consulta");
        var coordenacao = Assert.Single(perfis!, p => p.Nome == "Coordenação");

        var permissoesConsulta = await client.GetFromJsonAsync<List<PermissaoResponse>>(
            $"/api/v1/perfis/{consulta.Id}/permissoes");
        var permissoesCoordenacao = await client.GetFromJsonAsync<List<PermissaoResponse>>(
            $"/api/v1/perfis/{coordenacao.Id}/permissoes");

        Assert.NotNull(permissoesConsulta);
        Assert.Empty(permissoesConsulta!);
        Assert.NotNull(permissoesCoordenacao);
        Assert.Contains(permissoesCoordenacao!, p => p.Nome == "REGISTROS_GERENCIAR");
        Assert.DoesNotContain(permissoesCoordenacao!, p => p.Nome == "USUARIOS_ADMINISTRAR");
    }

    [Fact]
    public async Task PerfilConsulta_NaoPodeAdicionarEditarOuRemoverRegistros()
    {
        using var client = await CriarClienteAsync();
        var token = await CriarTokenComPerfilAsync(client, "Consulta");
        Autenticar(client, token);

        var listar = await client.GetAsync("/api/v1/cursos");
        Assert.Equal(HttpStatusCode.OK, listar.StatusCode);

        var escritas = new (HttpMethod Metodo, string Rota)[]
        {
            (HttpMethod.Post, "/api/v1/instrutores"),
            (HttpMethod.Put, "/api/v1/instrutores/1"),
            (HttpMethod.Delete, "/api/v1/instrutores/1"),
            (HttpMethod.Post, "/api/v1/instrutores/1/ativar"),
            (HttpMethod.Post, "/api/v1/instrutores/1/qualificacoes"),
            (HttpMethod.Post, "/api/v1/instrutores/1/disponibilidades"),
            (HttpMethod.Post, "/api/v1/instrutores/1/aptidoes"),
            (HttpMethod.Post, "/api/v1/cursos"),
            (HttpMethod.Put, "/api/v1/cursos/1"),
            (HttpMethod.Delete, "/api/v1/cursos/1"),
            (HttpMethod.Post, "/api/v1/modulos"),
            (HttpMethod.Post, "/api/v1/disciplinas"),
            (HttpMethod.Post, "/api/v1/ambientes"),
            (HttpMethod.Post, "/api/v1/ambientes/1/recursos"),
            (HttpMethod.Post, "/api/v1/recursos"),
            (HttpMethod.Post, "/api/v1/turmas"),
            (HttpMethod.Put, "/api/v1/turmas/1"),
            (HttpMethod.Delete, "/api/v1/turmas/1"),
            (HttpMethod.Post, "/api/v1/turmas/1/ocorrencias"),
            (HttpMethod.Put, "/api/v1/turmas/1/ocorrencias/1"),
            (HttpMethod.Delete, "/api/v1/turmas/1/ocorrencias/1"),
            (HttpMethod.Post, "/api/v1/periodos-letivos"),
            (HttpMethod.Post, "/api/v1/feriados-recessos"),
            (HttpMethod.Post, "/api/v1/programacoes"),
            (HttpMethod.Put, "/api/v1/programacoes/1"),
            (HttpMethod.Delete, "/api/v1/programacoes/1"),
            (HttpMethod.Post, "/api/v1/programacoes/1/gerar-previa"),
            (HttpMethod.Post, "/api/v1/programacoes/1/confirmar-geracao"),
            (HttpMethod.Post, "/api/v1/programacoes/1/recalcular-previa"),
            (HttpMethod.Post, "/api/v1/encontros"),
            (HttpMethod.Put, "/api/v1/encontros/1"),
            (HttpMethod.Post, "/api/v1/encontros/1/situacao")
        };

        foreach (var (metodo, rota) in escritas)
        {
            using var request = new HttpRequestMessage(metodo, rota);
            if (metodo != HttpMethod.Delete)
            {
                request.Content = Json("{}");
            }

            var response = await client.SendAsync(request);
            Assert.True(
                response.StatusCode == HttpStatusCode.Forbidden,
                $"{metodo} {rota} retornou {(int)response.StatusCode}");
        }
    }

    [Fact]
    public async Task PerfilCoordenacao_PodeAdicionarRegistros()
    {
        using var client = await CriarClienteAsync();
        var token = await CriarTokenComPerfilAsync(client, "Coordenação");
        Autenticar(client, token);

        var response = await client.PostAsJsonAsync(
            "/api/v1/cursos",
            new CriarCursoRequest($"Curso coordenação {Guid.NewGuid():N}", 40, null));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task TurmaOcorrencias_AdminCriaListaAtualizaERemove()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var turmaId = await CriarTurmaParaOcorrenciasAsync(
            client,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));
        var instrutorId = await CriarInstrutorAsync(client, $"Instrutor {Guid.NewGuid():N}");

        var criarProblema = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 10),
                "Problema observado em aula"));
        Assert.Equal(HttpStatusCode.Created, criarProblema.StatusCode);
        var problema = await criarProblema.Content.ReadFromJsonAsync<TurmaOcorrenciaResponse>();
        Assert.NotNull(problema);
        Assert.Equal(turmaId, problema!.TurmaId);
        Assert.Null(problema.Pontuacao);
        Assert.Null(problema.InstrutorNome);

        var criarPontuacao = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.PontuacaoInstrutor,
                new DateOnly(2026, 12, 20),
                "Pontuação da turma",
                8,
                instrutorId));
        Assert.Equal(HttpStatusCode.Created, criarPontuacao.StatusCode);
        var pontuacao = await criarPontuacao.Content.ReadFromJsonAsync<TurmaOcorrenciaResponse>();
        Assert.NotNull(pontuacao);
        Assert.Equal(8, pontuacao!.Pontuacao);
        Assert.Contains("Instrutor", pontuacao.InstrutorNome);

        var listar = await client.GetFromJsonAsync<List<TurmaOcorrenciaResponse>>(
            $"/api/v1/turmas/{turmaId}/ocorrencias");
        Assert.NotNull(listar);
        Assert.Equal(2, listar!.Count);
        Assert.Equal(pontuacao.Id, listar[0].Id);

        var atualizar = await client.PutAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias/{problema.Id}",
            new AtualizarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.CasoSucesso,
                new DateOnly(2026, 12, 15),
                "Problema resolvido com sucesso"));
        Assert.Equal(HttpStatusCode.NoContent, atualizar.StatusCode);

        var obtida = await client.GetFromJsonAsync<TurmaOcorrenciaResponse>(
            $"/api/v1/turmas/{turmaId}/ocorrencias/{problema.Id}");
        Assert.NotNull(obtida);
        Assert.Equal(TipoOcorrenciaTurma.CasoSucesso, obtida!.Tipo);
        Assert.Equal("Problema resolvido com sucesso", obtida.Descricao);

        var remover = await client.DeleteAsync($"/api/v1/turmas/{turmaId}/ocorrencias/{pontuacao.Id}");
        Assert.Equal(HttpStatusCode.NoContent, remover.StatusCode);

        var restantes = await client.GetFromJsonAsync<List<TurmaOcorrenciaResponse>>(
            $"/api/v1/turmas/{turmaId}/ocorrencias");
        Assert.NotNull(restantes);
        Assert.Single(restantes!);

        var auditoria = await client.GetAsync("/api/v1/auditoria?modulo=Turmas&operacao=CriarOcorrencia");
        Assert.Equal(HttpStatusCode.OK, auditoria.StatusCode);
        using var documento = JsonDocument.Parse(await auditoria.Content.ReadAsStringAsync());
        Assert.True(documento.RootElement.GetProperty("totalItens").GetInt32() >= 2);
    }

    [Fact]
    public async Task TurmaOcorrencias_ValidacoesEOcorrenciaDeOutraTurma()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var turmaId = await CriarTurmaParaOcorrenciasAsync(
            client,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));
        var outraTurmaId = await CriarTurmaParaOcorrenciasAsync(
            client,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var dataFora = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2027, 1, 5),
                "Fora do período"));
        Assert.Equal(HttpStatusCode.BadRequest, dataFora.StatusCode);

        var semPontuacao = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.PontuacaoInstrutor,
                new DateOnly(2026, 12, 10),
                "Sem pontuação",
                null,
                1));
        Assert.Equal(HttpStatusCode.BadRequest, semPontuacao.StatusCode);

        var pontuacaoFora = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.PontuacaoInstrutor,
                new DateOnly(2026, 12, 10),
                "Pontuação inválida",
                11,
                1));
        Assert.Equal(HttpStatusCode.BadRequest, pontuacaoFora.StatusCode);

        var pontuacaoEmProblema = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 10),
                "Problema com pontuação",
                5));
        Assert.Equal(HttpStatusCode.BadRequest, pontuacaoEmProblema.StatusCode);

        var instrutorInexistente = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.ObservacaoParticipante,
                new DateOnly(2026, 12, 10),
                "Observação",
                null,
                999999));
        Assert.Equal(HttpStatusCode.BadRequest, instrutorInexistente.StatusCode);

        var criar = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Deficiencia,
                new DateOnly(2026, 12, 10),
                "Deficiência identificada"));
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        var ocorrencia = await criar.Content.ReadFromJsonAsync<TurmaOcorrenciaResponse>();
        Assert.NotNull(ocorrencia);

        var obterOutraTurma = await client.GetAsync(
            $"/api/v1/turmas/{outraTurmaId}/ocorrencias/{ocorrencia!.Id}");
        Assert.Equal(HttpStatusCode.NotFound, obterOutraTurma.StatusCode);

        var atualizarOutraTurma = await client.PutAsJsonAsync(
            $"/api/v1/turmas/{outraTurmaId}/ocorrencias/{ocorrencia.Id}",
            new AtualizarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Deficiencia,
                new DateOnly(2026, 12, 10),
                "Tentativa"));
        Assert.Equal(HttpStatusCode.NotFound, atualizarOutraTurma.StatusCode);

        var removerOutraTurma = await client.DeleteAsync(
            $"/api/v1/turmas/{outraTurmaId}/ocorrencias/{ocorrencia.Id}");
        Assert.Equal(HttpStatusCode.NotFound, removerOutraTurma.StatusCode);
    }

    [Fact]
    public async Task TurmaOcorrencias_TurmaCanceladaNaoPermiteEscrita()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var turmaId = await CriarTurmaParaOcorrenciasAsync(
            client,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var criar = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 10),
                "Problema antes do cancelamento"));
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        var ocorrencia = await criar.Content.ReadFromJsonAsync<TurmaOcorrenciaResponse>();
        Assert.NotNull(ocorrencia);

        var cancelar = await client.DeleteAsync($"/api/v1/turmas/{turmaId}");
        Assert.Equal(HttpStatusCode.NoContent, cancelar.StatusCode);

        var nova = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 11),
                "Nova ocorrência"));
        Assert.Equal(HttpStatusCode.BadRequest, nova.StatusCode);

        var atualizar = await client.PutAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias/{ocorrencia!.Id}",
            new AtualizarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 11),
                "Atualização"));
        Assert.Equal(HttpStatusCode.BadRequest, atualizar.StatusCode);

        var remover = await client.DeleteAsync($"/api/v1/turmas/{turmaId}/ocorrencias/{ocorrencia.Id}");
        Assert.Equal(HttpStatusCode.BadRequest, remover.StatusCode);

        var listar = await client.GetAsync($"/api/v1/turmas/{turmaId}/ocorrencias");
        Assert.Equal(HttpStatusCode.OK, listar.StatusCode);
    }

    [Fact]
    public async Task PerfilConsulta_PodeConsultarOcorrenciasMasNaoAlterar()
    {
        using var client = await CriarClienteAsync();
        var adminToken = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, adminToken);

        var turmaId = await CriarTurmaParaOcorrenciasAsync(
            client,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var consultaToken = await CriarTokenComPerfilAsync(client, "Consulta");
        Autenticar(client, consultaToken);

        var listar = await client.GetAsync($"/api/v1/turmas/{turmaId}/ocorrencias");
        Assert.Equal(HttpStatusCode.OK, listar.StatusCode);

        var criar = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 10),
                "Sem permissão"));
        Assert.Equal(HttpStatusCode.Forbidden, criar.StatusCode);

        var atualizar = await client.PutAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias/1",
            new AtualizarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.Problema,
                new DateOnly(2026, 12, 10),
                "Sem permissão"));
        Assert.Equal(HttpStatusCode.Forbidden, atualizar.StatusCode);

        var remover = await client.DeleteAsync($"/api/v1/turmas/{turmaId}/ocorrencias/1");
        Assert.Equal(HttpStatusCode.Forbidden, remover.StatusCode);
    }

    [Fact]
    public async Task PerfilCoordenacao_PodeCriarOcorrencia()
    {
        using var client = await CriarClienteAsync();
        var adminToken = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, adminToken);

        var turmaId = await CriarTurmaParaOcorrenciasAsync(
            client,
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 31));

        var coordenacaoToken = await CriarTokenComPerfilAsync(client, "Coordenação");
        Autenticar(client, coordenacaoToken);

        var criar = await client.PostAsJsonAsync(
            $"/api/v1/turmas/{turmaId}/ocorrencias",
            new CriarTurmaOcorrenciaRequest(
                TipoOcorrenciaTurma.CasoSucesso,
                new DateOnly(2026, 12, 10),
                "Caso de sucesso"));
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
    }

    private async Task<(int CursoId, int ModuloId, int DisciplinaId, int TurmaId)> CriarEstruturaParaProgramacaoAsync(
        HttpClient client)
    {
        var criarCurso = await client.PostAsJsonAsync(
            "/api/v1/cursos",
            new CriarCursoRequest($"Curso programação {Guid.NewGuid():N}", 40, null));
        Assert.Equal(HttpStatusCode.Created, criarCurso.StatusCode);
        var cursoId = await LerIdAsync(criarCurso);

        var criarModulo = await client.PostAsJsonAsync(
            "/api/v1/modulos",
            new CriarModuloRequest(cursoId, "Módulo 1", 1));
        Assert.Equal(HttpStatusCode.Created, criarModulo.StatusCode);
        var moduloId = await LerIdAsync(criarModulo);

        var criarDisciplina = await client.PostAsJsonAsync(
            "/api/v1/disciplinas",
            new CriarDisciplinaRequest(moduloId, "Disciplina 1", 40));
        Assert.Equal(HttpStatusCode.Created, criarDisciplina.StatusCode);
        var disciplinaId = await LerIdAsync(criarDisciplina);

        var criarTurma = await client.PostAsJsonAsync(
            "/api/v1/turmas",
            new CriarTurmaRequest(
                $"T-{Guid.NewGuid():N}",
                cursoId,
                new DateOnly(2026, 12, 1),
                new DateOnly(2026, 12, 31),
                20));
        Assert.Equal(HttpStatusCode.Created, criarTurma.StatusCode);
        var turmaId = await LerIdAsync(criarTurma);

        return (cursoId, moduloId, disciplinaId, turmaId);
    }

    private async Task<int> CriarAptidaoAvaliadaAsync(
        HttpClient client,
        int instrutorId,
        int disciplinaId,
        StatusAptidao status)
    {
        var criar = await client.PostAsJsonAsync(
            $"/api/v1/instrutores/{instrutorId}/aptidoes",
            new CriarInstrutorDisciplinaAptidaoRequest(disciplinaId));
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        var aptidaoId = await LerIdAsync(criar);

        var avaliar = await client.PutAsJsonAsync(
            $"/api/v1/instrutores/{instrutorId}/aptidoes/{aptidaoId}/avaliar",
            new AvaliarInstrutorDisciplinaAptidaoRequest(status));
        Assert.Equal(HttpStatusCode.NoContent, avaliar.StatusCode);
        return aptidaoId;
    }

    [Fact]
    public async Task InstrutoresAptosPorDisciplina_RetornaSomenteAtivosComAptidaoApto()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var estrutura = await CriarEstruturaParaProgramacaoAsync(client);
        var instrutorAptoId = await CriarInstrutorAsync(client, $"Apto {Guid.NewGuid():N}");
        var instrutorPendenteId = await CriarInstrutorAsync(client, $"Pendente {Guid.NewGuid():N}");
        var instrutorInativoId = await CriarInstrutorAsync(client, $"Inativo {Guid.NewGuid():N}");

        await CriarAptidaoAvaliadaAsync(client, instrutorAptoId, estrutura.DisciplinaId, StatusAptidao.Apto);
        await CriarAptidaoAvaliadaAsync(client, instrutorPendenteId, estrutura.DisciplinaId, StatusAptidao.Pendente);
        await CriarAptidaoAvaliadaAsync(client, instrutorInativoId, estrutura.DisciplinaId, StatusAptidao.Apto);
        var inativar = await client.DeleteAsync($"/api/v1/instrutores/{instrutorInativoId}");
        Assert.Equal(HttpStatusCode.NoContent, inativar.StatusCode);

        var response = await client.GetAsync(
            $"/api/v1/instrutores/aptos?disciplinaId={estrutura.DisciplinaId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var instrutores = await response.Content.ReadFromJsonAsync<List<InstrutorResponse>>();
        Assert.NotNull(instrutores);
        var apto = Assert.Single(instrutores!, i => i.Id == instrutorAptoId);
        Assert.Equal([estrutura.DisciplinaId], apto.DisciplinasAptas);
        Assert.DoesNotContain(instrutores!, i => i.Id == instrutorPendenteId);
        Assert.DoesNotContain(instrutores!, i => i.Id == instrutorInativoId);

        var listar = await client.GetFromJsonAsync<List<InstrutorResponse>>("/api/v1/instrutores");
        Assert.NotNull(listar);
        Assert.Equal([estrutura.DisciplinaId], listar!.Single(i => i.Id == instrutorAptoId).DisciplinasAptas);
        Assert.Empty(listar!.Single(i => i.Id == instrutorPendenteId).DisciplinasAptas);
    }

    [Fact]
    public async Task Programacao_ComInstrutorSemHabilitacao_RetornaBadRequest()
    {
        using var client = await CriarClienteAsync();
        var token = await LoginAsync(client, SgiaaApiFactory.AdminEmail, SgiaaApiFactory.AdminPassword);
        Autenticar(client, token);

        var estrutura = await CriarEstruturaParaProgramacaoAsync(client);
        var instrutorId = await CriarInstrutorAsync(client, $"Instrutor {Guid.NewGuid():N}");

        var semHabilitacao = await client.PostAsJsonAsync(
            "/api/v1/programacoes",
            new CriarProgramacaoRequest(
                estrutura.CursoId,
                estrutura.ModuloId,
                estrutura.DisciplinaId,
                estrutura.TurmaId,
                instrutorId,
                null,
                new DateOnly(2026, 12, 14),
                new DateOnly(2026, 12, 20),
                [DiaSemana.Segunda, DiaSemana.Quarta],
                new TimeOnly(19, 0),
                new TimeOnly(21, 0)));
        Assert.Equal(HttpStatusCode.BadRequest, semHabilitacao.StatusCode);
        using (var documento = JsonDocument.Parse(await semHabilitacao.Content.ReadAsStringAsync()))
        {
            Assert.Contains("não está apto", documento.RootElement.GetProperty("detail").GetString());
        }

        await CriarAptidaoAvaliadaAsync(client, instrutorId, estrutura.DisciplinaId, StatusAptidao.Apto);

        var comHabilitacao = await client.PostAsJsonAsync(
            "/api/v1/programacoes",
            new CriarProgramacaoRequest(
                estrutura.CursoId,
                estrutura.ModuloId,
                estrutura.DisciplinaId,
                estrutura.TurmaId,
                instrutorId,
                null,
                new DateOnly(2026, 12, 14),
                new DateOnly(2026, 12, 20),
                [DiaSemana.Segunda, DiaSemana.Quarta],
                new TimeOnly(19, 0),
                new TimeOnly(21, 0)));
        Assert.Equal(HttpStatusCode.Created, comHabilitacao.StatusCode);
    }
}
