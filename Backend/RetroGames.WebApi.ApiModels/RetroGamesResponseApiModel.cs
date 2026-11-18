namespace RetroGames.WebApi.ApiModels;
public class RetroGamesResponseApiModel
{
    public int ResponseCode { get; set; } = ResponseCodes.SUCESSO;
    public string? ErrorMessage { get; set; }
}
