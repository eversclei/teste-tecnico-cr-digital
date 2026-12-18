using System.Text;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Requisicoes;
using Dapper;
using Npgsql;

namespace CrDigital.Api.Dados;

public sealed class OcorrenciasRepositorio(NpgsqlDataSource fonte, MetricasRequisicao metricas)
    : IOcorrenciasRepositorio
{
    private const int LimitePiaps = 12;
    private const int LimiteEscalonamentos = 15;

    internal const string DetalhesDosPiaps = """
        SELECT e.id, e.piap_id, COALESCE(e.nivel_origem, 'N1') AS nivel_origem,
               COALESCE(e.nivel_destino, 'N2') AS nivel_destino, e.campo_escalonado_id,
               COALESCE(e.motivo, '') AS motivo,
               COALESCE(to_char(e.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em
        FROM escalonamento e
        WHERE e.piap_id = ANY(@ids)
        ORDER BY e.id;

        SELECT c.id, alvo.id AS entidade_id, pe.nome AS autor, c.texto,
               COALESCE(to_char(c.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em
        FROM unnest(@ids) AS alvo(id)
        CROSS JOIN LATERAL (
            SELECT co.id, co.pessoa_id, co.texto, co.criado_em
            FROM comentario co
            WHERE co.entidade_tipo = 'PIAP' AND co.entidade_id = alvo.id
            ORDER BY co.criado_em DESC, co.id DESC
            LIMIT 5) c
        LEFT JOIN pessoa pe ON pe.id = c.pessoa_id
        ORDER BY alvo.id, c.criado_em DESC, c.id DESC;
        """;

    internal const int SelectsDosDetalhes = 2;

    public async Task<PiapsDados> ListarPiapsAsync(FiltroPiaps filtro, CancellationToken ct)
    {
        await using var conexao = await fonte.OpenConnectionAsync(ct);
        metricas.RegistrarConsultas(1);

        var linhas = await conexao.QueryAsync<PiapLinha>(new CommandDefinition(
            MontarPiaps(filtro),
            new { filtro.Status, filtro.Top3, Limite = LimitePiaps },
            cancellationToken: ct));

        var piaps = linhas.AsList();
        if (piaps.Count == 0)
        {
            return new PiapsDados([], [], []);
        }

        metricas.RegistrarConsultas(SelectsDosDetalhes);
        var ids = piaps.Select(p => p.Id).ToArray();
        await using var lote = await conexao.QueryMultipleAsync(
            new CommandDefinition(DetalhesDosPiaps, new { ids }, cancellationToken: ct));

        return new PiapsDados(
            Piaps: piaps,
            Escalonamentos: await lote.LerListaAsync<EscalonamentoLinha>(),
            Comentarios: await lote.LerListaAsync<ComentarioLinha>());
    }

    public async Task<IReadOnlyList<EscalonamentoLinha>> ListarEscalonamentosAsync(
        FiltroEscalonamentos filtro, CancellationToken ct)
    {
        await using var conexao = await fonte.OpenConnectionAsync(ct);
        metricas.RegistrarConsultas(1);

        var linhas = await conexao.QueryAsync<EscalonamentoLinha>(new CommandDefinition(
            MontarEscalonamentos(filtro),
            new { filtro.NivelOrigem, filtro.NivelDestino, Limite = LimiteEscalonamentos },
            cancellationToken: ct));
        return linhas.AsList();
    }

    internal static string MontarPiaps(FiltroPiaps filtro)
    {
        var sql = new StringBuilder("""
            SELECT p.id, COALESCE(p.planta_id, 0) AS planta_id, COALESCE(p.reuniao_id, 0) AS reuniao_id,
                   pe.id AS autor_id, pe.nome AS autor_nome, pe.cargo AS autor_cargo,
                   p.problema, p.impacto, p.acao_imediata,
                   COALESCE(p.top3, FALSE) AS top3, COALESCE(p.go_and_see, FALSE) AS go_and_see,
                   COALESCE(p.suporte_solicitado, FALSE) AS suporte_solicitado, p.status,
                   COALESCE(to_char(p.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em
            FROM piap p
            LEFT JOIN pessoa pe ON pe.id = p.criado_por
            WHERE TRUE
            """);

        if (filtro.Status is not null)
        {
            sql.Append(" AND UPPER(p.status) = @Status");
        }

        if (filtro.Top3 is not null)
        {
            sql.Append(" AND p.top3 = @Top3");
        }

        return sql.Append(" ORDER BY p.id LIMIT @Limite").ToString();
    }

    internal static string MontarEscalonamentos(FiltroEscalonamentos filtro)
    {
        var sql = new StringBuilder("""
            SELECT e.id, COALESCE(e.piap_id, 0) AS piap_id, COALESCE(e.nivel_origem, '') AS nivel_origem,
                   COALESCE(e.nivel_destino, '') AS nivel_destino, e.campo_escalonado_id,
                   COALESCE(e.motivo, '') AS motivo,
                   COALESCE(to_char(e.criado_em, 'YYYY-MM-DD HH24:MI:SS'), '') AS criado_em,
                   ant.id AS anterior_id, ant.nivel_origem AS anterior_nivel_origem,
                   ant.nivel_destino AS anterior_nivel_destino,
                   p.id AS resumo_piap_id, p.problema AS piap_problema, p.status AS piap_status,
                   COALESCE(p.planta_id, 0) AS piap_planta_id
            FROM escalonamento e
            LEFT JOIN escalonamento ant ON ant.id = e.campo_escalonado_id
            LEFT JOIN piap p ON p.id = e.piap_id
            WHERE TRUE
            """);

        if (filtro.NivelOrigem is not null)
        {
            sql.Append(" AND e.nivel_origem = @NivelOrigem");
        }

        if (filtro.NivelDestino is not null)
        {
            sql.Append(" AND e.nivel_destino = @NivelDestino");
        }

        return sql.Append(" ORDER BY e.id LIMIT @Limite").ToString();
    }
}
