using CrDigital.Api.Dados.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CrDigital.Testes;

public sealed class FabricaApi(string ambiente = "Development", Dictionary<string, string>? ajustes = null)
    : WebApplicationFactory<Program>
{
    public BancoSimulado Banco { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(ambiente);
        foreach (var (nome, valor) in ajustes ?? [])
        {
            builder.UseSetting(nome, valor);
        }

        builder.ConfigureTestServices(servicos =>
        {
            servicos.AddSingleton<IReunioesRepositorio>(Banco);
            servicos.AddSingleton<IDashboardRepositorio>(Banco);
            servicos.AddSingleton<IOcorrenciasRepositorio>(Banco);
            servicos.AddSingleton<IVerificadorBanco>(Banco);
        });
    }
}
