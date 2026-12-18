namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoIndicador(
    long Id, int IndicadorId, string Nome, string Unidade, string Periodo, double Real, double Acumulado,
    double? OverrideValor, double ValorEfetivo, string Origem, string Semaforo);
