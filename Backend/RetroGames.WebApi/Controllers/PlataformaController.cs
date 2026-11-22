using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;
namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlataformaController(IPlataformaService servico) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>> Listar()
    {
        var registros = await servico.ListarAsync();
        return Ok(new RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>
        {
            Data = registros.Select(registro => registro.ParaResponse()).ToList()
        });
    }
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> ListarPorId(int id)
    {
        var plataforma = await servico.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel> { Data = plataforma.ParaResponse() });
    }
    private static RetroGames.Model.Model.Plataforma Mapear(InserirPlataformaRequestApiModel r, int id) => new()
    {
        Id = id, Nome = r.Nome, Fabricante = r.Fabricante, AnoLancamento = r.AnoLancamento
    };
    [Authorize(Policy = "SomenteAdministrador")]
    [HttpPost]
    public async Task<IActionResult> Inserir(InserirPlataformaRequestApiModel r)
    {
        var criado = await servico.InserirAsync(Mapear(r, 0));
        var resposta = await servico.BuscarPorIdAsync(criado.Id);
        return CreatedAtAction(nameof(ListarPorId), new { id = criado.Id }, Envelope.Sucesso(resposta.ParaResponse()));
    }
    [Authorize(Policy = "SomenteAdministrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, AlterarPlataformaRequestApiModel r)
    {
        var modelo = Mapear(r, id);
        await servico.AlterarAsync(modelo);
        return Ok(Envelope.Sucesso(modelo.ParaResponse()));
    }
    [Authorize(Policy = "SomenteAdministrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await servico.ExcluirAsync(id);
        return Ok(Envelope.Sucesso());
    }
}
