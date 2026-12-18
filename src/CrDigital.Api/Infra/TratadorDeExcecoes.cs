using CrDigital.Api.Models.Respostas;
using Microsoft.AspNetCore.Diagnostics;
using Npgsql;

namespace CrDigital.Api.Infra;

public sealed class TratadorDeExcecoes(ILogger<TratadorDeExcecoes> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excecao, CancellationToken ct)
    {
        if (excecao is BadHttpRequestException requisicaoInvalida)
        {
            contexto.Response.StatusCode = requisicaoInvalida.StatusCode;
            await contexto.Response.WriteAsJsonAsync(new ErroResposta("Requisição inválida"), ct);
            return true;
        }

        var (codigo, mensagem) = excecao is NpgsqlException { IsTransient: true }
            ? (StatusCodes.Status503ServiceUnavailable, "Banco de dados indisponível")
            : (StatusCodes.Status500InternalServerError, "Erro interno");

        log.LogError(excecao, "Falha em {Metodo} {Caminho} (rastreio {Rastreio})",
            contexto.Request.Method, contexto.Request.Path, contexto.TraceIdentifier);

        contexto.Response.StatusCode = codigo;
        await contexto.Response.WriteAsJsonAsync(
            new ErroResposta(mensagem) { CodigoRastreio = contexto.TraceIdentifier }, ct);
        return true;
    }
}
