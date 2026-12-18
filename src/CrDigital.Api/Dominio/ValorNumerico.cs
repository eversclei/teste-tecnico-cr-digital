using System.Globalization;

namespace CrDigital.Api.Dominio;

public static class ValorNumerico
{
    public static double? Converter(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        var limpo = texto.Trim();

        limpo = limpo.LastIndexOf(',') > limpo.LastIndexOf('.')
            ? limpo.Replace(".", "").Replace(',', '.')
            : limpo.Replace(",", "");

        return double.TryParse(limpo, NumberStyles.Float, CultureInfo.InvariantCulture, out var valor)
               && double.IsFinite(valor)
            ? valor
            : null;
    }
}
