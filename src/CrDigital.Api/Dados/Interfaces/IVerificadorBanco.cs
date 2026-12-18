namespace CrDigital.Api.Dados.Interfaces;

public interface IVerificadorBanco
{
    Task VerificarAsync(CancellationToken ct);
}
