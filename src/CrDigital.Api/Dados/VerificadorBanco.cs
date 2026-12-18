using CrDigital.Api.Dados.Interfaces;
using Npgsql;

namespace CrDigital.Api.Dados;

public sealed class VerificadorBanco(NpgsqlDataSource fonte) : IVerificadorBanco
{
    public async Task VerificarAsync(CancellationToken ct)
    {
        await using var comando = fonte.CreateCommand("SELECT 1");
        await comando.ExecuteScalarAsync(ct);
    }
}
