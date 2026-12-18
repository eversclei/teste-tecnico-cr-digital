namespace CrDigital.Api.Models.Respostas;

public sealed record KpiResposta(
    long MedicaoId, int IndicadorId, string Nome, string Unidade, double Real, double Acumulado,
    double? OverrideValor, double ValorEfetivo, double Meta, string TipoPeriodo, string Origem, string Semaforo);
