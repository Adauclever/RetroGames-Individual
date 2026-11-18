using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi.Middlewares;
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excecao, CancellationToken cancelamento)
    {
        var resposta = new RetroGamesResponseApiModel();
        if (excecao is BusinessRuleException negocio)
        {
            contexto.Response.StatusCode = (int)negocio.Erro.Status;
            resposta.ResponseCode = negocio.Erro.Code;
            resposta.ErrorMessage = negocio.Message;
        }
        else
        {
            logger.LogError(excecao, "Falha inesperada ao processar {Metodo} {Caminho}.", contexto.Request.Method, contexto.Request.Path);
            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            resposta.ResponseCode = ResponseCodes.ERRO;
            resposta.ErrorMessage = "Ocorreu um erro interno. Tente novamente mais tarde.";
        }
        await contexto.Response.WriteAsJsonAsync(resposta, cancelamento);
        return true;
    }
}
