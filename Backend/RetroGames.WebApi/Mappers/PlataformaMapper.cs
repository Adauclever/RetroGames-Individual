using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi.Mappers;
public static class PlataformaMapper
{
    public static ListarPlataformaResponseApiModel ParaResponse(this Plataforma entidade) => new()
    {
        Id = entidade.Id, Nome = entidade.Nome, Fabricante = entidade.Fabricante, AnoLancamento = entidade.AnoLancamento
    };
}
