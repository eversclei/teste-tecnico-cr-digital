namespace CrDigital.Api.Dominio;

public static class Semaforo
{
    public const string Verde = "VERDE";
    public const string Amarelo = "AMARELO";
    public const string Vermelho = "VERMELHO";

    public static string Classificar(string? indicador, double valor, double limiteVerde, double limiteAmarelo)
    {
        var (atingeVerde, atingeAmarelo) = MaiorEhMelhor(indicador)
            ? (valor >= limiteVerde, valor >= limiteAmarelo)
            : (valor <= limiteVerde, valor <= limiteAmarelo);

        return (atingeVerde, atingeAmarelo) switch
        {
            (true, _) => Verde,
            (_, true) => Amarelo,
            _ => Vermelho
        };
    }

    private static bool MaiorEhMelhor(string? indicador) =>
        string.Equals(indicador?.Trim(), "OEE", StringComparison.OrdinalIgnoreCase);
}
