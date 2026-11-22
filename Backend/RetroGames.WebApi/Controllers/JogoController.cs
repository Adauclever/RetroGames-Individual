using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;
namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController(IJogoService servico) : ControllerBase
{
    [AllowAnonymous]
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
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(int id)
    {
        var jogo = await servico.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel> { Data = jogo.ParaDetalheResponse() });
    }
    private static RetroGames.Model.Model.Jogo Mapear(InserirJogoRequestApiModel r, int id) => new()
    {
        Id = id, Nome = r.Nome, Descricao = r.Descricao, AnoLancamento = r.AnoLancamento, Preco = r.Preco, Estoque = r.Estoque, IdPlataforma = r.IdPlataforma, IdCondicaoJogo = r.IdCondicaoJogo
    };
    [Authorize(Policy = "SomenteAdministrador")]
    [HttpPost]
    public async Task<IActionResult> Inserir(InserirJogoRequestApiModel r)
    {
        var criado = await servico.InserirAsync(Mapear(r, 0), r.IdsGeneros);
        var resposta = await servico.BuscarPorIdAsync(criado.Id);
        return CreatedAtAction(nameof(ListarPorId), new { id = criado.Id }, Envelope.Sucesso(resposta.ParaDetalheResponse()));
    }
    [Authorize(Policy = "SomenteAdministrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, AlterarJogoRequestApiModel r)
    {
        var modelo = Mapear(r, id);
        modelo.Ativo = r.Ativo;
        await servico.AlterarAsync(modelo, r.IdsGeneros);
        return Ok(Envelope.Sucesso(modelo));
    }
    [Authorize(Policy = "SomenteAdministrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await servico.DesativarAsync(id);
        return Ok(Envelope.Sucesso());
    }
}
