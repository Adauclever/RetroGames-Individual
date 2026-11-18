using System.Net;
namespace RetroGames.Services;

public class BusinessRuleException : Exception
{
    public (int Code, string Message, HttpStatusCode Status) Erro { get; }
    public BusinessRuleException((int Code, string Message, HttpStatusCode Status) erro) : base(erro.Message)
    {
        Erro = erro;
    }
}
