using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using RetroGames.Services;
using RetroGames.WebApi.Middlewares;
namespace RetroGames.WebApi.UnitTests;
public class GlobalExceptionHandlerTests
{
    [Theory]
    [InlineData(true, 404, 100)]
    [InlineData(false, 500, 1)]
    public async Task RespondeEnvelopeSemDetalhesInternos(bool negocio, int status, int codigo)
    {
        var contexto = new DefaultHttpContext();
        contexto.Response.Body = new MemoryStream();
        var logger = new Mock<ILogger<GlobalExceptionHandler>>();
        var handler = new GlobalExceptionHandler(logger.Object);
        Exception excecao = negocio ? new BusinessRuleException(BusinessErrors.PlataformaNaoEncontrada) : new Exception("SELECT senha FROM tabela_secreta C:/interno");
        Assert.True(await handler.TryHandleAsync(contexto, excecao, TestContext.Current.CancellationToken));
        Assert.Equal(status, contexto.Response.StatusCode);
        contexto.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(contexto.Response.Body, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(codigo, json.RootElement.GetProperty("responseCode").GetInt32());
        Assert.False(json.RootElement.TryGetProperty("data", out _));
        var mensagem = json.RootElement.GetProperty("errorMessage").GetString()!;
        Assert.DoesNotContain("SELECT", mensagem);
        Assert.DoesNotContain("C:/", mensagem);
        if (negocio) Assert.Equal("Plataforma não encontrada.", mensagem);
        else logger.Verify(l => l.Log(LogLevel.Error, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), excecao,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }
}
