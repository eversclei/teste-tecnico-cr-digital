namespace CrDigital.Api.Dominio;

public static class Tendencia
{
    public const string Estavel = "ESTAVEL";

    public static string Resolver(string? tendencia, string? trend)
    {
        if (!string.IsNullOrWhiteSpace(tendencia))
        {
            return tendencia;
        }

        return string.IsNullOrWhiteSpace(trend) ? Estavel : trend;
    }
}
