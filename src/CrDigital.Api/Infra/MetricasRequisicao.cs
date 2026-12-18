using System.Diagnostics;

namespace CrDigital.Api.Infra;

public sealed class MetricasRequisicao
{
    private readonly long _inicio = Stopwatch.GetTimestamp();

    public int ConsultasSql { get; private set; }

    public long TempoMs => (long)Stopwatch.GetElapsedTime(_inicio).TotalMilliseconds;

    public void RegistrarConsultas(int quantidade) => ConsultasSql += quantidade;
}
