using System.Net;
using System.Text.Json;
using CrDigital.Api.Dominio;
using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Requisicoes;
using Npgsql;

namespace CrDigital.Testes;

public sealed class ApiTestes : IAsyncLifetime
{
    private readonly FabricaApi _fabrica = new();
    private readonly BancoSimulado _banco;
    private readonly HttpClient _cliente;

    public ApiTestes()
    {
        _banco = _fabrica.Banco;
        _cliente = _fabrica.CreateClient();
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        _cliente.Dispose();
        await _fabrica.DisposeAsync();
    }

    private async Task<JsonElement> ObterAsync(string rota, HttpStatusCode esperado = HttpStatusCode.OK)
    {
        using var resposta = await _cliente.GetAsync(rota);
        return await LerAsync(resposta, esperado);
    }

    private static async Task<JsonElement> LerAsync(HttpResponseMessage resposta, HttpStatusCode esperado)
    {
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.True(esperado == resposta.StatusCode, $"Esperado {esperado}, recebido {resposta.StatusCode}: {corpo}");
        Assert.Equal("application/json", resposta.Content.Headers.ContentType?.MediaType);
        Assert.Equal("nosniff", Assert.Single(resposta.Headers.GetValues("X-Content-Type-Options")));
        return JsonDocument.Parse(corpo).RootElement;
    }

    private static string[] Campos(JsonElement objeto) => [.. objeto.EnumerateObject().Select(p => p.Name)];

    [Fact]
    public async Task Listagem_de_reunioes_mantem_os_campos_do_legado()
    {
        _banco.Reunioes = [new ReuniaoLinha { Id = 1, PlantaId = 2, PlantaNome = "Beta", PlantaCodigo = "PL-02" }];

        var json = await ObterAsync("/api/reunioes?plantaId=2&nivel=n4&turno=A");

        Assert.Equal(["total", "tempo_ms", "consultas_sql", "itens"], Campos(json));
        Assert.Equal(1, json.GetProperty("total").GetInt32());
        Assert.Equal(
            [
                "id", "planta_id", "planta_nome", "nivel", "data_reuniao", "dia_semana", "inicio", "fim", "status",
                "campo_timer_segundos", "resumo_texto", "total_participantes", "total_presentes", "total_piaps",
                "total_planos_abertos"
            ],
            Campos(json.GetProperty("itens")[0]));
        Assert.Equal(new FiltroReunioes(2, "N4", Turno.A), _banco.FiltroReunioes);
    }

    [Fact]
    public async Task Dashboard_mantem_os_campos_do_legado()
    {
        _banco.Dashboard = new DashboardDados(
            new PlantaLinha { Id = 1, Nome = "Alfa", Codigo = "PL-01" },
            [new SnapshotLinha { Id = 1, Periodo = "2026-12-01" }],
            [new MedicaoLinha { Id = 1, Nome = "Delay", Periodo = "2026-12-01" }]);

        var json = await ObterAsync("/api/dashboard/1?dias=5");

        Assert.Equal(["planta", "tempo_ms", "consultas_sql", "snapshots"], Campos(json));
        var snapshot = json.GetProperty("snapshots")[0];
        Assert.Equal(
            ["id", "planta_id", "periodo", "delay", "speed_loss", "waste", "oee", "tendencia", "recalculado", "kpis"],
            Campos(snapshot));
        Assert.Equal(
            [
                "medicao_id", "indicador_id", "nome", "unidade", "real", "acumulado", "override_valor",
                "valor_efetivo", "meta", "tipo_periodo", "origem", "semaforo"
            ],
            Campos(snapshot.GetProperty("kpis")[0]));
        Assert.Equal(5, _banco.Dias);
    }

    [Fact]
    public async Task Piaps_mantem_os_campos_do_legado()
    {
        _banco.Piaps = new PiapsDados(
            [new PiapLinha { Id = 1 }],
            [new EscalonamentoLinha { Id = 1, PiapId = 1 }],
            [new ComentarioLinha { Id = 1, EntidadeId = 1 }]);

        var item = (await ObterAsync("/api/piaps?status=aberto&top3=true")).GetProperty("itens")[0];

        Assert.Equal(
            [
                "id", "planta_id", "reuniao_id", "criado_por", "problema", "impacto", "acao_imediata", "top3",
                "go_and_see", "suporte_solicitado", "status", "criado_em", "escalonamentos", "comentarios"
            ],
            Campos(item));
        Assert.Equal(
            ["id", "nivel_origem", "nivel_destino", "campo_escalonado_id", "motivo", "criado_em"],
            Campos(item.GetProperty("escalonamentos")[0]));
        Assert.Equal(["id", "autor", "texto", "criado_em"], Campos(item.GetProperty("comentarios")[0]));
        Assert.Equal(new FiltroPiaps("ABERTO", true), _banco.FiltroPiaps);
    }

    [Fact]
    public async Task Escalonamentos_mantem_os_campos_do_legado()
    {
        _banco.Escalonamentos = [new EscalonamentoLinha { Id = 1 }];

        var item = (await ObterAsync("/api/escalonamentos?nivelOrigem=N1&nivelDestino=n2")).GetProperty("itens")[0];

        Assert.Equal(
            [
                "id", "piap_id", "nivel_origem", "nivel_destino", "campo_escalonado_id", "escalonamento_anterior",
                "motivo", "criado_em", "piap_resumo"
            ],
            Campos(item));
        Assert.Equal(JsonValueKind.Null, item.GetProperty("escalonamento_anterior").ValueKind);
        Assert.Equal(new FiltroEscalonamentos("N1", "N2"), _banco.FiltroEscalonamentos);
    }

    [Fact]
    public async Task Resumo_mantem_os_campos_do_legado()
    {
        _banco.Resumo = new ResumoDados(
            new ReuniaoLinha { Id = 1, PlantaNome = "Alfa" },
            [new ParticipanteLinha()], [new PilarLinha()], [new MedicaoLinha()],
            [new PlanoLinha { Id = 1 }], [new ComentarioLinha { EntidadeId = 1 }],
            [new PiapLinha { Id = 1 }], [new EscalonamentoLinha { PiapId = 1 }], [new ComentarioLinha()]);

        var json = await ObterAsync("/api/reunioes/1/resumo");

        Assert.Equal(
            [
                "tempo_ms", "consultas_sql", "reuniao", "tempo_total_pilares_segundos", "participantes", "pilares",
                "indicadores", "planos_acao", "piaps", "comentarios"
            ],
            Campos(json));
        Assert.Equal(
            [
                "id", "planta_id", "planta", "nivel", "data_reuniao", "dia_semana", "inicio", "fim", "status",
                "campo_timer_segundos", "resumo_texto"
            ],
            Campos(json.GetProperty("reuniao")));
        Assert.Equal(["nome", "codigo"], Campos(json.GetProperty("reuniao").GetProperty("planta")));
        Assert.Equal(
            ["pessoa_id", "nome", "email", "cargo", "presente", "papel"],
            Campos(json.GetProperty("participantes")[0]));
        Assert.Equal(
            ["pilar_id", "descricao", "ordem", "timer_segundos", "observacao"],
            Campos(json.GetProperty("pilares")[0]));
        Assert.Equal(
            [
                "id", "indicador_id", "nome", "unidade", "periodo", "real", "acumulado", "override_valor",
                "valor_efetivo", "origem", "semaforo"
            ],
            Campos(json.GetProperty("indicadores")[0]));
        var plano = json.GetProperty("planos_acao")[0];
        Assert.Equal(
            ["id", "dono", "descricao", "prazo", "status", "semaforo", "concluido", "comentarios"], Campos(plano));
        Assert.Equal(["texto", "criado_em"], Campos(plano.GetProperty("comentarios")[0]));
        var piap = json.GetProperty("piaps")[0];
        Assert.Equal(
            [
                "id", "criado_por_id", "problema", "impacto", "acao_imediata", "top3", "go_and_see",
                "suporte_solicitado", "status", "criado_em", "escalonamentos"
            ],
            Campos(piap));
        Assert.Equal(
            ["id", "nivel_origem", "nivel_destino", "campo_escalonado_id", "motivo"],
            Campos(piap.GetProperty("escalonamentos")[0]));
    }

    [Theory]
    [InlineData("/api/reunioes?plantaId=abc", "plantaId inválido")]
    [InlineData("/api/reunioes?plantaId=-1", "plantaId inválido")]
    [InlineData("/api/reunioes?plantaId=99999999999", "plantaId inválido")]
    [InlineData("/api/reunioes?nivel=N6", "nivel inválido")]
    [InlineData("/api/reunioes/abc/resumo", "ID de reunião inválido")]
    [InlineData("/api/reunioes/99999999999999999999/resumo", "ID de reunião inválido")]
    [InlineData("/api/dashboard/abc", "ID de planta inválido")]
    [InlineData("/api/dashboard/99999999999", "ID de planta inválido")]
    [InlineData("/api/dashboard/", "ID de planta inválido")]
    [InlineData("/api/piaps?status=a'--", "Filtro de status inválido")]
    [InlineData("/api/escalonamentos?nivelOrigem=X", "nivelOrigem inválido")]
    [InlineData("/api/escalonamentos?nivelDestino=N0", "nivelDestino inválido")]
    public async Task Parametro_invalido_retorna_400(string rota, string mensagem)
    {
        var json = await ObterAsync(rota, HttpStatusCode.BadRequest);

        Assert.Equal(mensagem, json.GetProperty("erro").GetString());
    }

    [Theory]
    [InlineData("/api/reunioes/123/resumo", "Reunião não encontrada")]
    [InlineData("/api/dashboard/123", "Planta não encontrada")]
    [InlineData("/api/inexistente", "Rota não encontrada")]
    public async Task Recurso_inexistente_retorna_404(string rota, string mensagem)
    {
        var json = await ObterAsync(rota, HttpStatusCode.NotFound);

        Assert.Equal(mensagem, json.GetProperty("erro").GetString());
    }

    [Fact]
    public async Task Metodo_diferente_de_get_retorna_405()
    {
        using var resposta = await _cliente.PostAsync("/api/piaps", null);

        var json = await LerAsync(resposta, HttpStatusCode.MethodNotAllowed);

        Assert.Equal("Método não permitido", json.GetProperty("erro").GetString());
        Assert.Equal("POST", json.GetProperty("metodo_recebido").GetString());
    }

    [Fact]
    public async Task Falha_inesperada_retorna_500_sem_expor_detalhes()
    {
        _banco.Falha = new InvalidOperationException("segredo interno");

        var json = await ObterAsync("/api/piaps", HttpStatusCode.InternalServerError);

        Assert.Equal("Erro interno", json.GetProperty("erro").GetString());
        Assert.False(string.IsNullOrEmpty(json.GetProperty("codigo_rastreio").GetString()));
        Assert.DoesNotContain("segredo", json.GetRawText());
    }

    [Fact]
    public async Task Banco_fora_do_ar_retorna_503()
    {
        _banco.Falha = new NpgsqlException("falha de rede", new TimeoutException());

        var json = await ObterAsync("/api/reunioes", HttpStatusCode.ServiceUnavailable);

        Assert.Equal("Banco de dados indisponível", json.GetProperty("erro").GetString());
    }

    [Fact]
    public async Task Saude_reflete_o_estado_do_banco()
    {
        var saudavel = await ObterAsync("/health");
        Assert.Equal("ok", saudavel.GetProperty("status").GetString());
        Assert.Equal("cr-digital-api", saudavel.GetProperty("servico").GetString());

        _banco.Falha = new NpgsqlException("falha de rede");
        var indisponivel = await ObterAsync("/health", HttpStatusCode.ServiceUnavailable);
        Assert.Equal("offline", indisponivel.GetProperty("banco").GetString());
    }
}
