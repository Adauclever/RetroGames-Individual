using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi.Mappers;
public static class JogoMapper
{
    public static ListarJogoServiceModel ParaService(this ListarJogoRequestApiModel modelo) => new()
    {
        IncluirInativos = modelo.IncluirInativos, Busca = modelo.Busca, IdPlataforma = modelo.IdPlataforma, IdGenero = modelo.IdGenero,
        Pagina = modelo.Pagina, TamanhoPagina = modelo.TamanhoPagina
    };
    public static ListarJogoResponseApiModel ParaResponse(this JogoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Jogo.Id, Nome = detalhe.Jogo.Nome, AnoLancamento = detalhe.Jogo.AnoLancamento,
        Preco = detalhe.Jogo.Preco, Estoque = detalhe.Jogo.Estoque, Ativo = detalhe.Jogo.Ativo,
        NomePlataforma = detalhe.NomePlataforma, DescricaoCondicao = detalhe.DescricaoCondicao,
        Generos = detalhe.Generos.Select(genero => genero.Nome).ToList()
    };
    public static ListarPorIdJogoResponseApiModel ParaDetalheResponse(this JogoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Jogo.Id, Nome = detalhe.Jogo.Nome, Descricao = detalhe.Jogo.Descricao,
        AnoLancamento = detalhe.Jogo.AnoLancamento, Preco = detalhe.Jogo.Preco, Estoque = detalhe.Jogo.Estoque,
        Ativo = detalhe.Jogo.Ativo, IdPlataforma = detalhe.Jogo.IdPlataforma, NomePlataforma = detalhe.NomePlataforma,
        IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo, DescricaoCondicao = detalhe.DescricaoCondicao,
        Generos = detalhe.Generos.Select(genero => genero.ParaResponse()).ToList()
    };
}
