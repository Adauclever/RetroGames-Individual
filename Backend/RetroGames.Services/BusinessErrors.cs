using System.Net;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.Services;

public static class BusinessErrors
{
    public static readonly (int Code, string Message, HttpStatusCode Status) PlataformaNaoEncontrada = Criar(ResponseCodes.PLATAFORMA_NAO_ENCONTRADA, HttpStatusCode.NotFound);
    public static readonly (int Code, string Message, HttpStatusCode Status) PlataformaNomeDuplicado = Criar(ResponseCodes.PLATAFORMA_NOME_DUPLICADO, HttpStatusCode.Conflict);
    public static readonly (int Code, string Message, HttpStatusCode Status) PlataformaPossuiJogos = Criar(ResponseCodes.PLATAFORMA_POSSUI_JOGOS, HttpStatusCode.Conflict);
    public static readonly (int Code, string Message, HttpStatusCode Status) JogoNaoEncontrado = Criar(ResponseCodes.JOGO_NAO_ENCONTRADO, HttpStatusCode.NotFound);
    public static readonly (int Code, string Message, HttpStatusCode Status) PlataformaInexistente = Criar(ResponseCodes.PLATAFORMA_INEXISTENTE, HttpStatusCode.BadRequest);
    public static readonly (int Code, string Message, HttpStatusCode Status) CondicaoInexistente = Criar(ResponseCodes.CONDICAO_INEXISTENTE, HttpStatusCode.BadRequest);
    public static readonly (int Code, string Message, HttpStatusCode Status) GeneroInexistente = Criar(ResponseCodes.GENERO_INEXISTENTE, HttpStatusCode.BadRequest);
    public static readonly (int Code, string Message, HttpStatusCode Status) ValoresJogoInvalidos = Criar(ResponseCodes.MODEL_STATE_INVALIDO, HttpStatusCode.BadRequest);
    public static readonly (int Code, string Message, HttpStatusCode Status) PaginacaoInvalida = Criar(ResponseCodes.MODEL_STATE_INVALIDO, HttpStatusCode.BadRequest);
    private static (int Code, string Message, HttpStatusCode Status) Criar((int Code, string DefaultMessage) erro, HttpStatusCode status)
        => (erro.Code, erro.DefaultMessage, status);
}

