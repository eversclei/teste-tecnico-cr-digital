namespace CrDigital.Api.Models.Respostas;

public sealed record ReuniaoItem(
    long Id, int PlantaId, string PlantaNome, string Nivel, string DataReuniao, string DiaSemana,
    string Inicio, string Fim, string Status, int CampoTimerSegundos, string ResumoTexto,
    int TotalParticipantes, int TotalPresentes, int TotalPiaps, int TotalPlanosAbertos);
