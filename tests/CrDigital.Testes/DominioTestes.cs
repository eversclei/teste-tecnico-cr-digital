using CrDigital.Api.Dominio;
using CrDigital.Api.Models.Requisicoes;

namespace CrDigital.Testes;

public class DominioTestes
{
    [Theory]
    [InlineData(85, "VERDE")]
    [InlineData(84.99, "AMARELO")]
    [InlineData(75, "AMARELO")]
    [InlineData(74.99, "VERMELHO")]
    public void Semaforo_do_oee_considera_que_maior_e_melhor(double valor, string esperado) =>
        Assert.Equal(esperado, Semaforo.Classificar("OEE", valor, limiteVerde: 85, limiteAmarelo: 75));

    [Theory]
    [InlineData("Delay", 4, "VERDE")]
    [InlineData("Delay", 4.01, "AMARELO")]
    [InlineData("Speed Loss", 8, "AMARELO")]
    [InlineData("Waste", 8.01, "VERMELHO")]
    public void Semaforo_das_perdas_considera_que_menor_e_melhor(string indicador, double valor, string esperado) =>
        Assert.Equal(esperado, Semaforo.Classificar(indicador, valor, limiteVerde: 4, limiteAmarelo: 8));

    [Theory]
    [InlineData("4.49", 4.49)]
    [InlineData("4,49", 4.49)]
    [InlineData(" 85 ", 85)]
    [InlineData("1.234,56", 1234.56)]
    [InlineData("1,234.56", 1234.56)]
    [InlineData("-2,5", -2.5)]
    public void Converte_numero_com_virgula_ou_ponto(string texto, double esperado) =>
        Assert.Equal(esperado, ValorNumerico.Converter(texto));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("n/d")]
    [InlineData("1.234.567")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public void Texto_que_nao_e_numero_vira_nulo(string? texto) => Assert.Null(ValorNumerico.Converter(texto));

    [Theory]
    [InlineData("QUEDA", "MELHORA", "QUEDA")]
    [InlineData(null, "MELHORA", "MELHORA")]
    [InlineData(" ", null, "ESTAVEL")]
    public void Tendencia_usa_o_campo_atual_depois_o_antigo_depois_o_padrao(
        string? tendencia, string? trend, string esperado) =>
        Assert.Equal(esperado, Tendencia.Resolver(tendencia, trend));

    [Theory]
    [InlineData(null, 10)]
    [InlineData("abc", 10)]
    [InlineData("0", 10)]
    [InlineData("31", 10)]
    [InlineData("1", 1)]
    [InlineData("30", 30)]
    public void Dias_fora_da_faixa_usam_o_padrao(string? texto, int esperado) =>
        Assert.Equal(esperado, Filtros.InterpretarDias(texto));

    [Theory]
    [InlineData("manha", Turno.A)]
    [InlineData("B", Turno.B)]
    [InlineData(" Noite ", Turno.C)]
    [InlineData("madrugada", null)]
    [InlineData(null, null)]
    public void Turno_aceita_letra_ou_nome(string? texto, Turno? esperado) =>
        Assert.Equal(esperado, Filtros.InterpretarTurno(texto));

    [Fact]
    public void Filtro_de_reunioes_normaliza_os_valores()
    {
        Assert.True(Filtros.TentarReunioes(" 3 ", " n2 ", "tarde", out var filtro, out var erro));

        Assert.Null(erro);
        Assert.Equal(new FiltroReunioes(3, "N2", Turno.B), filtro);
    }

    [Theory]
    [InlineData("sim", true)]
    [InlineData("0", false)]
    [InlineData("talvez", null)]
    public void Filtro_top3_aceita_variacoes_e_ignora_o_desconhecido(string texto, bool? esperado)
    {
        Assert.True(Filtros.TentarPiaps("aberto", texto, out var filtro, out _));

        Assert.Equal(new FiltroPiaps("ABERTO", esperado), filtro);
    }
}
