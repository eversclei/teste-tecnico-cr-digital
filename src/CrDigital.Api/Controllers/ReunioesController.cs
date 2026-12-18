using System.ComponentModel;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Dominio;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Respostas;
using CrDigital.Api.Montagem;
using Microsoft.AspNetCore.Mvc;

namespace CrDigital.Api.Controllers;

[ApiController]
[Route("api/reunioes")]
[Tags("Reuniões")]
[ProducesResponseType<ErroResposta>(StatusCodes.Status400BadRequest)]
public sealed class ReunioesController(IReunioesRepositorio repositorio, MetricasRequisicao metricas) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista reuniões com presença, PIAPS e planos em aberto")]
    [ProducesResponseType<ListaResposta<ReuniaoItem>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ListaResposta<ReuniaoItem>>> Listar(
        [Description("Identificador da planta")] string? plantaId,
        [Description("Nível da reunião: N1 a N5")] string? nivel,
        [Description("Turno de início: A (manhã), B (tarde) ou C (noite)")] string? turno,
        CancellationToken ct)
    {
        if (!Filtros.TentarReunioes(plantaId, nivel, turno, out var filtro, out var erro))
        {
            return BadRequest(erro);
        }

        var linhas = await repositorio.ListarAsync(filtro, ct);
        var itens = linhas.Select(Montador.Reuniao).ToList();
        return new ListaResposta<ReuniaoItem>(itens.Count, metricas.TempoMs, metricas.ConsultasSql, itens);
    }

    [HttpGet("{id}/resumo")]
    [EndpointSummary("Síntese completa de uma reunião")]
    [ProducesResponseType<ResumoResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErroResposta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResumoResposta>> Resumir(
        [Description("Identificador da reunião")] string id, CancellationToken ct)
    {
        if (!Filtros.TentarId(id, out long reuniaoId))
        {
            return BadRequest(new ErroResposta("ID de reunião inválido"));
        }

        var dados = await repositorio.ObterResumoAsync(reuniaoId, ct);
        return dados is null
            ? NotFound(new ErroResposta("Reunião não encontrada"))
            : Montador.Resumo(dados, metricas.TempoMs, metricas.ConsultasSql);
    }
}
