using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Models.Respostas;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace CrDigital.Api.Controllers;

[ApiController]
[Route("health")]
[Tags("Saúde")]
public sealed class SaudeController(IVerificadorBanco verificador, ILogger<SaudeController> log) : ControllerBase
{
    private const string Servico = "cr-digital-api";

    [HttpGet]
    [EndpointSummary("Situação do serviço e da conexão com o banco")]
    [ProducesResponseType<SaudeResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType<SaudeResposta>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<SaudeResposta>> Verificar(CancellationToken ct)
    {
        try
        {
            await verificador.VerificarAsync(ct);
            return new SaudeResposta("ok", Servico, "postgres");
        }
        catch (NpgsqlException excecao)
        {
            log.LogWarning(excecao, "Banco indisponível na verificação de saúde");
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable, new SaudeResposta("erro", Servico, "offline"));
        }
    }
}
