namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoReuniao(
    long Id, int PlantaId, ResumoPlanta? Planta, string Nivel, string DataReuniao, string DiaSemana,
    string Inicio, string Fim, string Status, int CampoTimerSegundos, string ResumoTexto);
