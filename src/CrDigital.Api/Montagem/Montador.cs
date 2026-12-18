using CrDigital.Api.Dominio;
using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Respostas;

namespace CrDigital.Api.Montagem;

public static class Montador
{
    public static ReuniaoItem Reuniao(ReuniaoLinha r) => new(
        Id: r.Id,
        PlantaId: r.PlantaId,
        PlantaNome: r.PlantaNome is null
            ? $"Unidade #{r.PlantaId}"
            : $"{r.PlantaNome} ({r.PlantaCodigo ?? "N/A"})",
        Nivel: r.Nivel ?? "N1",
        DataReuniao: r.DataReuniao,
        DiaSemana: r.DiaSemana,
        Inicio: r.Inicio,
        Fim: r.Fim,
        Status: r.Status ?? "ABERTA",
        CampoTimerSegundos: r.CampoTimerSegundos,
        ResumoTexto: r.ResumoTexto,
        TotalParticipantes: r.TotalParticipantes,
        TotalPresentes: r.TotalPresentes,
        TotalPiaps: r.TotalPiaps,
        TotalPlanosAbertos: r.TotalPlanosAbertos);

    public static IReadOnlyList<SnapshotResposta> Snapshots(DashboardDados dados)
    {
        var medicoesPorDia = dados.Medicoes.ToLookup(m => m.Periodo);
        return [.. dados.Snapshots.Select(s => Snapshot(s, medicoesPorDia[s.Periodo]))];
    }

    public static KpiResposta Kpi(MedicaoLinha m)
    {
        var (valorOverride, efetivo, semaforo) = Apurar(m);

        return new KpiResposta(
            MedicaoId: m.Id,
            IndicadorId: m.IndicadorId,
            Nome: m.Nome ?? "Desconhecido",
            Unidade: m.Unidade ?? "%",
            Real: m.Real,
            Acumulado: m.Acumulado,
            OverrideValor: valorOverride,
            ValorEfetivo: efetivo,
            Meta: ValorNumerico.Converter(m.MetaValor) ?? m.MetaPadrao,
            TipoPeriodo: string.IsNullOrWhiteSpace(m.MetaTipoPeriodo) ? "DIA" : m.MetaTipoPeriodo,
            Origem: m.Origem ?? "SISTEMA",
            Semaforo: semaforo);
    }

    public static IReadOnlyList<PiapItem> Piaps(PiapsDados dados)
    {
        var escalonamentos = dados.Escalonamentos.ToLookup(e => e.PiapId);
        var comentarios = dados.Comentarios.ToLookup(c => c.EntidadeId);
        return [.. dados.Piaps.Select(p => Piap(p, escalonamentos[p.Id], comentarios[p.Id]))];
    }

    public static EscalonamentoItem Escalonamento(EscalonamentoLinha e) => new(
        Id: e.Id,
        PiapId: e.PiapId,
        NivelOrigem: e.NivelOrigem,
        NivelDestino: e.NivelDestino,
        CampoEscalonadoId: e.CampoEscalonadoId,
        EscalonamentoAnterior: e.AnteriorId is { } anterior
            ? new EscalonamentoAnterior(anterior, e.AnteriorNivelOrigem, e.AnteriorNivelDestino)
            : null,
        Motivo: e.Motivo,
        CriadoEm: e.CriadoEm,
        PiapResumo: e.ResumoPiapId is null ? null : new PiapResumo(e.PiapProblema, e.PiapStatus, e.PiapPlantaId));

    public static ResumoResposta Resumo(ResumoDados dados, long tempoMs, int consultasSql)
    {
        var comentariosPorPlano = dados.ComentariosPlanos.ToLookup(c => c.EntidadeId);
        var escalonamentosPorPiap = dados.Escalonamentos.ToLookup(e => e.PiapId);

        return new ResumoResposta(
            TempoMs: tempoMs,
            ConsultasSql: consultasSql,
            Reuniao: ReuniaoDoResumo(dados.Reuniao),
            TempoTotalPilaresSegundos: dados.Pilares.Sum(p => p.TimerSegundos),
            Participantes: [.. dados.Participantes.Select(Participante)],
            Pilares: [.. dados.Pilares.Select(Pilar)],
            Indicadores: [.. dados.Medicoes.Select(Indicador)],
            PlanosAcao: [.. dados.Planos.Select(p => Plano(p, comentariosPorPlano[p.Id]))],
            Piaps: [.. dados.Piaps.Select(p => PiapDoResumo(p, escalonamentosPorPiap[p.Id]))],
            Comentarios: [.. dados.Comentarios.Select(Comentario)]);
    }

    private static SnapshotResposta Snapshot(SnapshotLinha s, IEnumerable<MedicaoLinha> medicoes) => new(
        Id: s.Id,
        PlantaId: s.PlantaId,
        Periodo: s.Periodo,
        Delay: s.Delay,
        SpeedLoss: s.SpeedLoss,
        Waste: s.Waste,
        Oee: s.Oee,
        Tendencia: Tendencia.Resolver(s.Tendencia, s.Trend),
        Recalculado: s.Recalculado,
        Kpis: [.. medicoes.Select(Kpi)]);

    private static PiapItem Piap(
        PiapLinha p, IEnumerable<EscalonamentoLinha> escalonamentos, IEnumerable<ComentarioLinha> comentarios) => new(
        Id: p.Id,
        PlantaId: p.PlantaId,
        ReuniaoId: p.ReuniaoId,
        CriadoPor: Pessoa(p.AutorId, p.AutorNome, p.AutorCargo),
        Problema: p.Problema ?? "",
        Impacto: p.Impacto ?? "",
        AcaoImediata: p.AcaoImediata ?? "",
        Top3: p.Top3,
        GoAndSee: p.GoAndSee,
        SuporteSolicitado: p.SuporteSolicitado,
        Status: p.Status ?? "",
        CriadoEm: p.CriadoEm,
        Escalonamentos: [.. escalonamentos.Select(EscalonamentoDoPiap)],
        Comentarios: [.. comentarios.Select(Comentario)]);

    private static PiapEscalonamento EscalonamentoDoPiap(EscalonamentoLinha e) => new(
        Id: e.Id,
        NivelOrigem: e.NivelOrigem,
        NivelDestino: e.NivelDestino,
        CampoEscalonadoId: e.CampoEscalonadoId,
        Motivo: e.Motivo,
        CriadoEm: e.CriadoEm);

    private static ResumoReuniao ReuniaoDoResumo(ReuniaoLinha r) => new(
        Id: r.Id,
        PlantaId: r.PlantaId,
        Planta: r.PlantaNome is null ? null : new ResumoPlanta(r.PlantaNome, r.PlantaCodigo),
        Nivel: r.Nivel ?? "N1",
        DataReuniao: r.DataReuniao,
        DiaSemana: r.DiaSemana,
        Inicio: r.Inicio,
        Fim: r.Fim,
        Status: r.Status ?? "",
        CampoTimerSegundos: r.CampoTimerSegundos,
        ResumoTexto: r.ResumoTexto);

    private static ResumoParticipante Participante(ParticipanteLinha p) => new(
        PessoaId: p.PessoaId,
        Nome: p.Nome ?? "Desconhecido",
        Email: p.Email,
        Cargo: p.Cargo,
        Presente: p.Presente,
        Papel: p.Papel ?? "PARTICIPANTE");

    private static ResumoPilar Pilar(PilarLinha p) => new(
        PilarId: p.PilarId,
        Descricao: p.Descricao ?? "Pilar",
        Ordem: p.Ordem,
        TimerSegundos: p.TimerSegundos,
        Observacao: p.Observacao);

    private static ResumoIndicador Indicador(MedicaoLinha m)
    {
        var (valorOverride, efetivo, semaforo) = Apurar(m);

        return new ResumoIndicador(
            Id: m.Id,
            IndicadorId: m.IndicadorId,
            Nome: m.Nome ?? "KPI",
            Unidade: m.Unidade ?? "%",
            Periodo: m.Periodo,
            Real: m.Real,
            Acumulado: m.Acumulado,
            OverrideValor: valorOverride,
            ValorEfetivo: efetivo,
            Origem: m.Origem ?? "SISTEMA",
            Semaforo: semaforo);
    }

    private static ResumoPlano Plano(PlanoLinha p, IEnumerable<ComentarioLinha> comentarios) => new(
        Id: p.Id,
        Dono: Pessoa(p.DonoId, p.DonoNome, p.DonoCargo),
        Descricao: p.Descricao,
        Prazo: p.Prazo,
        Status: p.Status,
        Semaforo: p.Semaforo,
        Concluido: p.Concluido,
        Comentarios: [.. comentarios.Select(c => new ResumoPlanoComentario(c.Texto, c.CriadoEm))]);

    private static ResumoPiap PiapDoResumo(PiapLinha p, IEnumerable<EscalonamentoLinha> escalonamentos) => new(
        Id: p.Id,
        CriadoPorId: p.CriadoPorId,
        Problema: p.Problema,
        Impacto: p.Impacto,
        AcaoImediata: p.AcaoImediata,
        Top3: p.Top3,
        GoAndSee: p.GoAndSee,
        SuporteSolicitado: p.SuporteSolicitado,
        Status: p.Status,
        CriadoEm: p.CriadoEm,
        Escalonamentos: [.. escalonamentos.Select(EscalonamentoDoResumo)]);

    private static ResumoEscalonamento EscalonamentoDoResumo(EscalonamentoLinha e) => new(
        Id: e.Id,
        NivelOrigem: e.NivelOrigem,
        NivelDestino: e.NivelDestino,
        CampoEscalonadoId: e.CampoEscalonadoId,
        Motivo: e.Motivo);

    private static (double? Override, double Efetivo, string Semaforo) Apurar(MedicaoLinha m)
    {
        var valorOverride = ValorNumerico.Converter(m.OverrideValor);
        var efetivo = valorOverride ?? m.Real;
        var semaforo = m.Nome is null
            ? Semaforo.Verde
            : Semaforo.Classificar(m.Nome, efetivo, m.LimiteVerde, m.LimiteAmarelo);

        return (valorOverride, efetivo, semaforo);
    }

    private static PessoaResposta? Pessoa(int? id, string? nome, string? cargo) =>
        id is { } valor ? new PessoaResposta(valor, nome, cargo) : null;

    private static ComentarioResposta Comentario(ComentarioLinha c) =>
        new(c.Id, c.Autor ?? "N/A", c.Texto, c.CriadoEm);
}
