using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CrDigital.Testes;

public class LogTestes
{
    [Theory]
    [InlineData("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Information, false)]
    [InlineData("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning, true)]
    [InlineData("Microsoft.Hosting.Lifetime", LogLevel.Information, true)]
    [InlineData("CrDigital.Api.Infra.TratadorDeExcecoes", LogLevel.Error, true)]
    public void Registra_so_o_necessario(string categoria, LogLevel nivel, bool esperado)
    {
        using var fabrica = new FabricaApi();
        var log = fabrica.Services.GetRequiredService<ILoggerFactory>().CreateLogger(categoria);

        Assert.Equal(esperado, log.IsEnabled(nivel));
    }
}
