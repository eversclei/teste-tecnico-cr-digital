using Npgsql;

namespace CrDigital.Api.Infra;

public static class ConfiguracaoBanco
{
    public static string MontarConexao(IConfiguration configuracao)
    {
        return new NpgsqlConnectionStringBuilder
        {
            Host = Ler("PGR_DB_HOST", "localhost"),
            Port = int.TryParse(Ler("PGR_DB_PORT", "55432"), out var porta)
                ? porta
                : throw new InvalidOperationException("PGR_DB_PORT deve ser um número."),
            Database = Ler("PGR_DB_NAME", "pgr_teste"),
            Username = Ler("PGR_DB_USER", "pgr_dev"),
            Password = Ler("PGR_DB_PASSWORD", "pgr_dev_password"),
            ApplicationName = "cr-digital-api",
            MaxPoolSize = 20,
            Timeout = 5,
            CommandTimeout = 15,
            MaxAutoPrepare = 50
        }.ConnectionString;

        string Ler(string chave, string padrao) =>
            configuracao[chave] is { } valor && !string.IsNullOrWhiteSpace(valor) ? valor.Trim() : padrao;
    }
}
