using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Respostas;
using CrDigital.Api.Montagem;

namespace CrDigital.Testes;

public class MontadorTestes
{
    private static MedicaoLinha Oee(double real, string? valorOverride = null, string? meta = null) => new()
    {
        Id = 1, IndicadorId = 4, Nome = "OEE", Unidade = "%", Periodo = "2026-12-01", Real = real,
        OverrideValor = valorOverride, LimiteVerde = 85, LimiteAmarelo = 75, MetaPadrao = 85, MetaValor = meta
    };

    private static ResumoDados Resumo(
        IReadOnlyList<PilarLinha>? pilares = null,
        IReadOnlyList<MedicaoLinha>? medicoes = null,
        IReadOnlyList<PlanoLinha>? planos = null,
        IReadOnlyList<ComentarioLinha>? comentariosPlanos = null,
        IReadOnlyList<PiapLinha>? piaps = null,
        IReadOnlyList<EscalonamentoLinha>? escalonamentos = null) => new(
        new ReuniaoLinha { Id = 1, PlantaId = 2 }, [], pilares ?? [], medicoes ?? [], planos ?? [],
        comentariosPlanos ?? [], piaps ?? [], escalonamentos ?? [], []);

    [Fact]
    public void Override_define_o_valor_efetivo_e_a_cor_mas_preserva_o_real()
    {
        var kpi = Montador.Kpi(Oee(real: 90, valorOverride: "70,5"));

        Assert.Equal(90, kpi.Real);
        Assert.Equal(70.5, kpi.OverrideValor);
        Assert.Equal(70.5, kpi.ValorEfetivo);
        Assert.Equal("VERMELHO", kpi.Semaforo);
    }

    [Fact]
    public void Override_invalido_e_ignorado()
    {
        var kpi = Montador.Kpi(Oee(real: 90, valorOverride: "sem leitura"));

        Assert.Null(kpi.OverrideValor);
        Assert.Equal(90, kpi.ValorEfetivo);
        Assert.Equal("VERDE", kpi.Semaforo);
    }

    [Theory]
    [InlineData("88,5", 88.5)]
    [InlineData("indefinida", 85)]
    [InlineData(null, 85)]
    public void Meta_do_periodo_prevalece_sobre_a_do_indicador(string? meta, double esperada)
    {
        var kpi = Montador.Kpi(Oee(real: 80, meta: meta));

        Assert.Equal(esperada, kpi.Meta);
        Assert.Equal("DIA", kpi.TipoPeriodo);
    }

    [Theory]
    [InlineData(90)]
    [InlineData(80)]
    [InlineData(60)]
    public void Dashboard_e_resumo_classificam_o_oee_da_mesma_forma(double valor)
    {
        var medicao = Oee(valor);

        var noResumo = Assert.Single(Montador.Resumo(Resumo(medicoes: [medicao]), 0, 0).Indicadores);

        Assert.Equal(Montador.Kpi(medicao).Semaforo, noResumo.Semaforo);
    }

    [Fact]
    public void Snapshot_recebe_apenas_as_medicoes_do_proprio_dia()
    {
        var outroDia = new MedicaoLinha { Id = 9, Nome = "Delay", Periodo = "2026-11-30" };
        var dados = new DashboardDados(
            new PlantaLinha { Id = 1 },
            [
                new SnapshotLinha { Id = 10, Periodo = "2026-12-01" },
                new SnapshotLinha { Id = 8, Periodo = "2026-11-29" }
            ],
            [Oee(80), outroDia]);

        var snapshots = Montador.Snapshots(dados);

        Assert.Equal([10L, 8L], snapshots.Select(s => s.Id));
        Assert.Equal(1, Assert.Single(snapshots[0].Kpis).MedicaoId);
        Assert.Empty(snapshots[1].Kpis);
        Assert.Equal("ESTAVEL", snapshots[0].Tendencia);
    }

    [Fact]
    public void Resumo_soma_os_pilares_e_associa_os_filhos_ao_pai_correto()
    {
        var dados = Resumo(
            pilares: [new PilarLinha { PilarId = 1, TimerSegundos = 90 }, new PilarLinha { PilarId = 2, TimerSegundos = 60 }],
            planos: [new PlanoLinha { Id = 1, DonoId = 7, DonoNome = "Dono" }, new PlanoLinha { Id = 2 }],
            comentariosPlanos: [new ComentarioLinha { Id = 5, EntidadeId = 2, Texto = "ok" }],
            piaps: [new PiapLinha { Id = 1 }, new PiapLinha { Id = 2 }],
            escalonamentos: [new EscalonamentoLinha { Id = 3, PiapId = 1 }]);

        var resumo = Montador.Resumo(dados, 12, 9);

        Assert.Equal(150, resumo.TempoTotalPilaresSegundos);
        Assert.Equal("Dono", resumo.PlanosAcao[0].Dono?.Nome);
        Assert.Empty(resumo.PlanosAcao[0].Comentarios);
        Assert.Null(resumo.PlanosAcao[1].Dono);
        Assert.Equal("ok", Assert.Single(resumo.PlanosAcao[1].Comentarios).Texto);
        Assert.Equal(3, Assert.Single(resumo.Piaps[0].Escalonamentos).Id);
        Assert.Empty(resumo.Piaps[1].Escalonamentos);
        Assert.Null(resumo.Reuniao.Planta);
    }

    [Fact]
    public void Piap_recebe_seus_escalonamentos_e_comentarios()
    {
        var dados = new PiapsDados(
            [new PiapLinha { Id = 1, AutorId = 4, AutorNome = "Autor" }, new PiapLinha { Id = 2 }],
            [new EscalonamentoLinha { Id = 6, PiapId = 2, CampoEscalonadoId = 5 }],
            [new ComentarioLinha { Id = 8, EntidadeId = 1 }]);

        var piaps = Montador.Piaps(dados);

        Assert.Equal("Autor", piaps[0].CriadoPor?.Nome);
        Assert.Equal("N/A", Assert.Single(piaps[0].Comentarios).Autor);
        Assert.Empty(piaps[0].Escalonamentos);
        Assert.Null(piaps[1].CriadoPor);
        Assert.Equal(5, Assert.Single(piaps[1].Escalonamentos).CampoEscalonadoId);
    }

    [Fact]
    public void Escalonamento_mostra_o_anterior_e_o_piap_somente_quando_existem()
    {
        var completo = Montador.Escalonamento(new EscalonamentoLinha
        {
            Id = 2, CampoEscalonadoId = 1, AnteriorId = 1, AnteriorNivelOrigem = "N1", AnteriorNivelDestino = "N2",
            ResumoPiapId = 9, PiapProblema = "Parada", PiapPlantaId = 3
        });
        var isolado = Montador.Escalonamento(new EscalonamentoLinha { Id = 1 });

        Assert.Equal("N2", completo.EscalonamentoAnterior?.NivelDestino);
        Assert.Equal("Parada", completo.PiapResumo?.Problema);
        Assert.Null(isolado.EscalonamentoAnterior);
        Assert.Null(isolado.PiapResumo);
    }

    [Fact]
    public void Nome_da_planta_tem_formato_com_codigo_e_alternativa_sem_cadastro()
    {
        var comPlanta = new ReuniaoLinha { PlantaId = 1, PlantaNome = "Unidade Alfa", PlantaCodigo = "PL-01" };

        Assert.Equal("Unidade Alfa (PL-01)", Montador.Reuniao(comPlanta).PlantaNome);
        Assert.Equal("Unidade #7", Montador.Reuniao(new ReuniaoLinha { PlantaId = 7 }).PlantaNome);
    }
}
