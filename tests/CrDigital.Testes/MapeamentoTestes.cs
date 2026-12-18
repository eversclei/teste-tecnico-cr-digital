using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using CrDigital.Api.Models.Banco;
using Dapper;

namespace CrDigital.Testes;

public class MapeamentoTestes
{
    public MapeamentoTestes() => DefaultTypeMap.MatchNamesWithUnderscores = true;

    public static TheoryData<Type> Linhas => new(typeof(ReuniaoLinha).Assembly.GetTypes()
        .Where(t => t.Namespace == typeof(ReuniaoLinha).Namespace && t.Name.EndsWith("Linha")));

    [Theory]
    [MemberData(nameof(Linhas))]
    public void Todas_as_colunas_chegam_a_propriedade_correspondente(Type tipo)
    {
        var propriedades = tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var esperados = propriedades.Select((p, i) => ValorDistinto(p, i + 1)).ToArray();

        var linha = Ler(tipo, propriedades, esperados);

        Assert.Equal(esperados, propriedades.Select(p => p.GetValue(linha)));
    }

    [Fact]
    public void Nulo_do_banco_continua_nulo_nas_propriedades_opcionais()
    {
        var propriedades = new[]
        {
            typeof(PiapLinha).GetProperty(nameof(PiapLinha.AutorId))!,
            typeof(PiapLinha).GetProperty(nameof(PiapLinha.Problema))!
        };

        var piap = (PiapLinha)Ler(typeof(PiapLinha), propriedades, [DBNull.Value, DBNull.Value]);

        Assert.Null(piap.AutorId);
        Assert.Null(piap.Problema);
        Assert.Equal("", piap.CriadoEm);
    }

    private static object Ler(Type tipo, PropertyInfo[] propriedades, object[] valores)
    {
        using var tabela = new DataTable();
        foreach (var propriedade in propriedades)
        {
            tabela.Columns.Add(JsonNamingPolicy.SnakeCaseLower.ConvertName(propriedade.Name), TipoBase(propriedade));
        }

        tabela.Rows.Add(valores);
        using var leitor = tabela.CreateDataReader();
        return Assert.Single(leitor.Parse(tipo).ToList());
    }

    private static object ValorDistinto(PropertyInfo propriedade, int ordem) => TipoBase(propriedade) switch
    {
        var t when t == typeof(string) => propriedade.Name,
        var t when t == typeof(bool) => true,
        var t => Convert.ChangeType(ordem, t, CultureInfo.InvariantCulture)
    };

    private static Type TipoBase(PropertyInfo propriedade) =>
        Nullable.GetUnderlyingType(propriedade.PropertyType) ?? propriedade.PropertyType;
}
