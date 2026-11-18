using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi.Mappers;
public static class GeneroMapper
{
    public static ListarGeneroResponseApiModel ParaResponse(this Genero entidade) => new()
    {
        Id = entidade.Id, Nome = entidade.Nome
    };
}
