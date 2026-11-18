using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;
namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController(IJogoService servico) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> Listar([FromQuery] ListarJogoRequestApiModel modelo)
    {
        var resultado = await servico.ListarAsync(modelo.ParaService());
        return Ok(new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>
        {
            Data = new()
            {
                Itens = resultado.Jogos.Select(jogo => jogo.ParaResponse()).ToList(),
                Pagina = modelo.Pagina, TamanhoPagina = modelo.TamanhoPagina, TotalItens = resultado.Total
            }
        });
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(int id)
    {
        var jogo = await servico.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel> { Data = jogo.ParaDetalheResponse() });
    }
}
