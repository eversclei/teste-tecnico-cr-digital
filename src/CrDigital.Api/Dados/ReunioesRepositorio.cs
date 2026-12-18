using System.Text;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Dominio;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Requisicoes;
using Dapper;
using Npgsql;

namespace CrDigital.Api.Dados;

public sealed class ReunioesRepositorio(NpgsqlDataSource fonte, MetricasRequisicao metricas) : IReunioesRepositorio
{
    private const int Limite = 12;

    private const string AgregacoesDaPagina = """
        SELECT p.id,
               COALESCE(p.planta_id, 0) AS planta_id,
               pl.nome AS planta_nome,
               pl.codigo AS planta_codigo,
               p.nivel,
               COALESCE(to_char(p.data_reuniao, 'YYYY-MM-DD'), '') AS data_reuniao,
               COALESCE(p.dia_semana, '') AS dia_semana,
               COALESCE(to_char(p.inicio, 'YYYY-MM-DD HH24:MI:SS'), '') AS inicio,
               COALESCE(to_char(p.fim, 'YYYY-MM-DD HH24:MI:SS'), '') AS fim,
               p.status,
               COALESCE(p.campo_timer_segundos, 0) AS campo_timer_segundos,
               COALESCE(p.resumo_texto, '') AS resumo_texto,
               presenca.participantes AS total_participantes,
               presenca.presentes AS total_presentes,
               anomalias.total AS total_piaps,
               planos.abertos AS total_planos_abertos
        FROM pagina p
        LEFT JOIN planta pl ON pl.id = p.planta_id
        CROSS JOIN LATERAL (
            SELECT count(*)::int AS participantes, (count(*) FILTER (WHERE ru.presente))::int AS presentes
            FROM reuniao_usuario ru WHERE ru.reuniao_id = p.id) presenca
        CROSS JOIN LATERAL (
            SELECT count(*)::int AS total FROM piap WHERE piap.reuniao_id = p.id) anomalias
        CROSS JOIN LATERAL (
            SELECT count(*)::int AS abertos FROM plano_acao pa
            WHERE pa.reuniao_id = p.id
              AND pa.concluido IS NOT TRUE
              AND UPPER(COALESCE(pa.status, '')) NOT IN ('CONCLUIDO', 'CANCELADO')) planos
        ORDER BY p.id
        """;

    internal const string Resumo = """
        SELECT r.id,
               COALESCE(r.planta_id, 0) AS planta_id,
               pl.nome AS planta_nome,
               pl.codigo AS planta_codigo,
               r.nivel,
               COALESCE(to_char(r.data_reuniao, 'YYYY-MM-DD'), '') AS data_reuniao,
               COALESCE(r.dia_semana, '') AS dia_semana,
               COALESCE(to_char(r.inicio, 'YYYY-MM-DD HH24:MI:SS'), '') AS inicio,
               COALESCE(to_char(r.fim, 'YYYY-MM-DD HH24:MI:SS'), '') AS fim,
               r.status,
               COALESCE(r.campo_timer_segundos, 0) AS campo_timer_segundos,
               COALESCE(r.resumo_texto, '') AS resumo_texto
        FROM reuniao r
        LEFT JOIN planta pl ON pl.id = r.planta_id
        WHERE r.id = @id;

        SELECT ru.pessoa_id, pe.nome, pe.email, pe.cargo, COALESCE(ru.presente, FALSE) AS presente, ru.papel
        FROM reuniao_usuario ru
        LEFT JOIN pessoa pe ON pe.id = ru.pessoa_id
        WHERE ru.reuniao_id = @id
        ORDER BY ru.pessoa_id;

        SELECT rp.pilar_id, pi.descricao, COALESCE(pi.ordem, 0)::int AS ordem,
               COALESCE(rp.timer_segundos, 0) AS timer_segundos, COALESCE(rp.observacao, '') AS observacao
        FROM reuniao_pilar rp
        LEFT JOIN pilar pi ON pi.id = rp.pilar_id
        WHERE rp.reuniao_id = @id
        ORDER BY pi.ordem, rp.pilar_id;

        SELECT v.id, COALESCE(v.indicador_id, 0) AS indicador_id, i.nome, i.unidade,
               COALESCE(to_char(v.periodo, 'YYYY-MM-DD'), '') AS periodo,
               COALESCE(v.real, 0) AS real, COALESCE(v.acumulado, 0) AS acumulado,
               v.override_valor, v.origem,
               COALESCE(i.limite_verde, 0) AS limite_verde, COALESCE(i.limite_amarelo, 0) AS limite_amarelo
        FROM indicador_valor v
        LEFT JOIN indicador i ON i.id = v.indicador_id
        WHERE v.reuniao_id = @id
        ORDER BY v.id;

        SELECT pa.id, pe.id AS dono_id, pe.nome AS dono_nome, pe.cargo AS dono_cargo,
               COALESCE(pa.descricao, '') AS descricao,
               COALESCE(to_char(pa.prazo, 'YYYY-MM-DD'), '') AS prazo,
               COALESCE(pa.status, '') AS status, COALESCE(pa.semaforo, '') AS semaforo,
               COALESCE(pa.concluido, FALSE) AS concluido
        FROM plano_acao pa
        LEFT JOIN pessoa pe ON pe.id = pa.dono_id
        WHERE pa.reuniao_id = @id
        ORDER BY pa.id;

        SELECT c.id, c.entidade_id, c.texto,
               COALESCE(to_char(c.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em
        FROM plano_acao pa
        JOIN comentario c ON c.entidade_tipo = 'PLANO' AND c.entidade_id = pa.id
        WHERE pa.reuniao_id = @id
        ORDER BY c.id;

        SELECT p.id, COALESCE(p.criado_por, 0) AS criado_por_id, p.problema, p.impacto, p.acao_imediata,
               COALESCE(p.top3, FALSE) AS top3, COALESCE(p.go_and_see, FALSE) AS go_and_see,
               COALESCE(p.suporte_solicitado, FALSE) AS suporte_solicitado, p.status,
               COALESCE(to_char(p.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em
        FROM piap p
        WHERE p.reuniao_id = @id
        ORDER BY p.id;

        SELECT e.id, e.piap_id, COALESCE(e.nivel_origem, '') AS nivel_origem,
               COALESCE(e.nivel_destino, '') AS nivel_destino, e.campo_escalonado_id,
               COALESCE(e.motivo, '') AS motivo
        FROM piap p
        JOIN escalonamento e ON e.piap_id = p.id
        WHERE p.reuniao_id = @id
        ORDER BY e.id;

        SELECT c.id, c.entidade_id, pe.nome AS autor, c.texto,
               COALESCE(to_char(c.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em
        FROM comentario c
        LEFT JOIN pessoa pe ON pe.id = c.pessoa_id
        WHERE c.entidade_tipo = 'REUNIAO' AND c.entidade_id = @id
        ORDER BY c.id;
        """;

    internal const int SelectsDoResumo = 9;

    public async Task<IReadOnlyList<ReuniaoLinha>> ListarAsync(FiltroReunioes filtro, CancellationToken ct)
    {
        await using var conexao = await fonte.OpenConnectionAsync(ct);
        metricas.RegistrarConsultas(1);

        var linhas = await conexao.QueryAsync<ReuniaoLinha>(new CommandDefinition(
            MontarListagem(filtro),
            new { filtro.PlantaId, filtro.Nivel, Limite },
            cancellationToken: ct));
        return linhas.AsList();
    }

    public async Task<ResumoDados?> ObterResumoAsync(long id, CancellationToken ct)
    {
        await using var conexao = await fonte.OpenConnectionAsync(ct);
        metricas.RegistrarConsultas(SelectsDoResumo);

        await using var lote = await conexao.QueryMultipleAsync(
            new CommandDefinition(Resumo, new { id }, cancellationToken: ct));

        var reuniao = await lote.ReadSingleOrDefaultAsync<ReuniaoLinha>();
        if (reuniao is null)
        {
            return null;
        }

        return new ResumoDados(
            Reuniao: reuniao,
            Participantes: await lote.LerListaAsync<ParticipanteLinha>(),
            Pilares: await lote.LerListaAsync<PilarLinha>(),
            Medicoes: await lote.LerListaAsync<MedicaoLinha>(),
            Planos: await lote.LerListaAsync<PlanoLinha>(),
            ComentariosPlanos: await lote.LerListaAsync<ComentarioLinha>(),
            Piaps: await lote.LerListaAsync<PiapLinha>(),
            Escalonamentos: await lote.LerListaAsync<EscalonamentoLinha>(),
            Comentarios: await lote.LerListaAsync<ComentarioLinha>());
    }

    internal static string MontarListagem(FiltroReunioes filtro)
    {
        var sql = new StringBuilder("WITH pagina AS (SELECT * FROM reuniao WHERE TRUE");

        if (filtro.PlantaId is not null)
        {
            sql.Append(" AND planta_id = @PlantaId");
        }

        if (filtro.Nivel is not null)
        {
            sql.Append(" AND nivel = @Nivel");
        }

        sql.Append(filtro.Turno switch
        {
            Turno.A => " AND EXTRACT(HOUR FROM inicio) >= 6 AND EXTRACT(HOUR FROM inicio) < 14",
            Turno.B => " AND EXTRACT(HOUR FROM inicio) >= 14 AND EXTRACT(HOUR FROM inicio) < 22",
            Turno.C => " AND (EXTRACT(HOUR FROM inicio) >= 22 OR EXTRACT(HOUR FROM inicio) < 6)",
            _ => ""
        });

        return sql.Append(" ORDER BY id LIMIT @Limite)\n").Append(AgregacoesDaPagina).ToString();
    }
}
