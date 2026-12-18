using Dapper;

namespace CrDigital.Api.Dados;

internal static class LeituraEmLote
{
    public static async Task<IReadOnlyList<T>> LerListaAsync<T>(this SqlMapper.GridReader lote)
    {
        var linhas = await lote.ReadAsync<T>();
        return linhas.AsList();
    }
}
