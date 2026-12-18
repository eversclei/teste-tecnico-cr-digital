using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using CrDigital.Api.Models.Requisicoes;
using CrDigital.Api.Models.Respostas;

namespace CrDigital.Api.Dominio;

public static partial class Filtros
{
    public const int SnapshotsPadrao = 10;
    public const int SnapshotsMaximo = 30;

    private static readonly string[] Niveis = ["N1", "N2", "N3", "N4", "N5"];

    public static bool TentarReunioes(
        string? plantaId,
        string? nivel,
        string? turno,
        [NotNullWhen(true)] out FiltroReunioes? filtro,
        [NotNullWhen(false)] out ErroResposta? erro)
    {
        filtro = null;
        erro = null;
        int? idPlanta = null;

        if (!string.IsNullOrWhiteSpace(plantaId))
        {
            if (!TentarId(plantaId, out int id))
            {
                erro = new ErroResposta("plantaId inválido") { ValorRecebido = plantaId };
                return false;
            }

            idPlanta = id;
        }

        if (!TentarNivel(nivel, out var nivelLimpo))
        {
            erro = new ErroResposta("nivel inválido") { ValoresAceitos = Niveis };
            return false;
        }

        filtro = new FiltroReunioes(idPlanta, nivelLimpo, InterpretarTurno(turno));
        return true;
    }

    public static bool TentarPiaps(
        string? status,
        string? top3,
        [NotNullWhen(true)] out FiltroPiaps? filtro,
        [NotNullWhen(false)] out ErroResposta? erro)
    {
        filtro = null;
        erro = null;

        var statusLimpo = Normalizar(status);
        if (statusLimpo is not null && !FormatoStatus().IsMatch(statusLimpo))
        {
            erro = new ErroResposta("Filtro de status inválido");
            return false;
        }

        filtro = new FiltroPiaps(statusLimpo, InterpretarBooleano(top3));
        return true;
    }

    public static bool TentarEscalonamentos(
        string? origem,
        string? destino,
        [NotNullWhen(true)] out FiltroEscalonamentos? filtro,
        [NotNullWhen(false)] out ErroResposta? erro)
    {
        filtro = null;
        erro = null;

        if (!TentarNivel(origem, out var nivelOrigem))
        {
            erro = new ErroResposta("nivelOrigem inválido");
            return false;
        }

        if (!TentarNivel(destino, out var nivelDestino))
        {
            erro = new ErroResposta("nivelDestino inválido");
            return false;
        }

        filtro = new FiltroEscalonamentos(nivelOrigem, nivelDestino);
        return true;
    }

    public static bool TentarId(string? texto, out int id) =>
        int.TryParse(texto?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out id);

    public static bool TentarId(string? texto, out long id) =>
        long.TryParse(texto?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out id);

    public static int InterpretarDias(string? dias) =>
        TentarId(dias, out int valor) && valor is >= 1 and <= SnapshotsMaximo ? valor : SnapshotsPadrao;

    public static Turno? InterpretarTurno(string? turno) => Normalizar(turno) switch
    {
        "A" or "MANHA" => Turno.A,
        "B" or "TARDE" => Turno.B,
        "C" or "NOITE" => Turno.C,
        _ => null
    };

    private static bool? InterpretarBooleano(string? texto) => Normalizar(texto) switch
    {
        "TRUE" or "1" or "SIM" => true,
        "FALSE" or "0" or "NAO" => false,
        _ => null
    };

    private static bool TentarNivel(string? texto, out string? nivel)
    {
        nivel = Normalizar(texto);
        return nivel is null || Niveis.Contains(nivel);
    }

    private static string? Normalizar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim().ToUpperInvariant();

    [GeneratedRegex("^[A-Z0-9_]+$")]
    private static partial Regex FormatoStatus();
}
