using CrDigital.Api.Dados;
using CrDigital.Api.Dominio;
using CrDigital.Api.Models.Requisicoes;

namespace CrDigital.Testes;

public class SqlTestes
{
    [Fact]
    public void Listagem_sem_filtro_nao_restringe_por_planta_nem_nivel()
    {
        var sql = ReunioesRepositorio.MontarListagem(new FiltroReunioes(null, null, null));

        Assert.DoesNotContain("@PlantaId", sql);
        Assert.DoesNotContain("@Nivel", sql);
        Assert.DoesNotContain("EXTRACT", sql);
    }

    [Fact]
    public void Listagem_com_filtros_usa_parametros()
    {
        var sql = ReunioesRepositorio.MontarListagem(new FiltroReunioes(98765, "N3", Turno.C));

        Assert.Contains("planta_id = @PlantaId", sql);
        Assert.Contains("nivel = @Nivel", sql);
        Assert.Contains("EXTRACT(HOUR FROM inicio) >= 22 OR", sql);
        Assert.DoesNotContain("98765", sql);
        Assert.DoesNotContain("N3", sql);
    }

    [Fact]
    public void Piaps_e_escalonamentos_usam_parametros()
    {
        var piaps = OcorrenciasRepositorio.MontarPiaps(new FiltroPiaps("XPTO", true));
        var escalonamentos = OcorrenciasRepositorio.MontarEscalonamentos(new FiltroEscalonamentos("N4", "N5"));

        Assert.Contains("UPPER(p.status) = @Status", piaps);
        Assert.Contains("p.top3 = @Top3", piaps);
        Assert.DoesNotContain("XPTO", piaps);
        Assert.Contains("e.nivel_origem = @NivelOrigem", escalonamentos);
        Assert.Contains("e.nivel_destino = @NivelDestino", escalonamentos);
        Assert.DoesNotContain("N4", escalonamentos);
    }

    [Theory]
    [InlineData(ReunioesRepositorio.Resumo, ReunioesRepositorio.SelectsDoResumo)]
    [InlineData(DashboardRepositorio.Dashboard, DashboardRepositorio.SelectsDoDashboard)]
    [InlineData(OcorrenciasRepositorio.DetalhesDosPiaps, OcorrenciasRepositorio.SelectsDosDetalhes)]
    public void Contagem_de_consultas_acompanha_o_lote(string sql, int contagem)
    {
        var comandos = sql.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        Assert.Equal(contagem, comandos.Length);
    }

    [Fact]
    public void Valores_diferentes_do_mesmo_filtro_geram_o_mesmo_texto()
    {
        Assert.Equal(
            ReunioesRepositorio.MontarListagem(new FiltroReunioes(1, "N1", Turno.A)),
            ReunioesRepositorio.MontarListagem(new FiltroReunioes(2, "N5", Turno.A)));
        Assert.Equal(
            OcorrenciasRepositorio.MontarPiaps(new FiltroPiaps("ABERTO", true)),
            OcorrenciasRepositorio.MontarPiaps(new FiltroPiaps("CONCLUIDO", false)));
    }

    [Fact]
    public void Cada_combinacao_de_filtros_tem_o_proprio_texto()
    {
        int?[] plantas = [null, 1];
        string?[] niveis = [null, "N1"];
        Turno?[] turnos = [null, Turno.A, Turno.B, Turno.C];
        bool?[] top3 = [null, true];

        var reunioes = from planta in plantas from nivel in niveis from turno in turnos
            select ReunioesRepositorio.MontarListagem(new FiltroReunioes(planta, nivel, turno));
        var piaps = from status in niveis from valor in top3
            select OcorrenciasRepositorio.MontarPiaps(new FiltroPiaps(status, valor));
        var escalonamentos = from origem in niveis from destino in niveis
            select OcorrenciasRepositorio.MontarEscalonamentos(new FiltroEscalonamentos(origem, destino));

        Assert.Equal(24, reunioes.Concat(piaps).Concat(escalonamentos).Distinct().Count());
    }
}
