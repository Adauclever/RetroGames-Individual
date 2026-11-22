using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class JogoService(IRepositorySet repositorio, IUsuarioAtualService? usuario = null) : IJogoService
{
    public async Task<(List<JogoDetalheServiceModel> Jogos, int Total)> ListarAsync(ListarJogoServiceModel filtro)
    {
        if (filtro.Pagina < 1 || filtro.TamanhoPagina < 1 ||
            (long)(filtro.Pagina - 1) * filtro.TamanhoPagina > int.MaxValue)
            throw new BusinessRuleException(BusinessErrors.PaginacaoInvalida);

        int[]? ids = null;
        if (filtro.IdGenero.HasValue)
        {
            var vinculos = await repositorio.JogoGenero.ListarTodosAsync();
            ids = vinculos.Where(vinculo => vinculo.IdGenero == filtro.IdGenero.Value)
                .Select(vinculo => vinculo.IdJogo).Distinct().ToArray();
        }
        var pagina = await repositorio.Jogo.ListarAsync(filtro.Busca?.Trim(), filtro.IdPlataforma,
            ids, filtro.IncluirInativos && usuario?.Administrador == true, filtro.Pagina, filtro.TamanhoPagina);
        return (await MontarDetalhesAsync(pagina.Jogos), pagina.Total);
    }

    public async Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id)
    {
        var jogo = await ObterJogoAsync(id);
        // O detalhe público também respeita a visibilidade do catálogo (RN04).
        if (!jogo.Ativo && usuario?.Administrador != true) throw new BusinessRuleException(BusinessErrors.JogoNaoEncontrado);
        return (await MontarDetalhesAsync([jogo])).Single();
    }

    public async Task<Jogo> InserirAsync(Jogo jogo, IReadOnlyCollection<int> idsGeneros)
    {
        ValidarValores(jogo);
        await ValidarReferenciasAsync(jogo, idsGeneros);
        jogo.Nome = jogo.Nome.Trim();
        jogo.Ativo = true;
        jogo.Cadastro = DateTime.UtcNow;
        var opcoesTransacao = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout
        };
        using (var transacao = new TransactionScope(TransactionScopeOption.Required,
            opcoesTransacao, TransactionScopeAsyncFlowOption.Enabled))
        {
            jogo.Id = await repositorio.Jogo.InserirAsync(jogo);
            await repositorio.JogoGenero.InserirAsync(jogo.Id, idsGeneros.Distinct().ToArray());
            transacao.Complete();
        }
        return jogo;
    }

    public async Task AlterarAsync(Jogo jogo, IReadOnlyCollection<int> idsGeneros)
    {
        var atual = await ObterJogoAsync(jogo.Id);
        ValidarValores(jogo);
        await ValidarReferenciasAsync(jogo, idsGeneros);
        jogo.Nome = jogo.Nome.Trim();
        jogo.Cadastro = atual.Cadastro;
        if (usuario?.Administrador != true) jogo.Ativo = atual.Ativo;
        var opcoesTransacao = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout
        };
        using (var transacao = new TransactionScope(TransactionScopeOption.Required,
            opcoesTransacao, TransactionScopeAsyncFlowOption.Enabled))
        {
            await repositorio.Jogo.AlterarAsync(jogo);
            await repositorio.JogoGenero.RemoverPorJogoAsync(jogo.Id);
            await repositorio.JogoGenero.InserirAsync(jogo.Id, idsGeneros.Distinct().ToArray());
            transacao.Complete();
        }
    }

    public async Task DesativarAsync(int id)
    {
        await ObterJogoAsync(id);
        await repositorio.Jogo.DesativarAsync(id);
    }

    private async Task<Jogo> ObterJogoAsync(int id) =>
        await repositorio.Jogo.BuscarPorIdAsync(id)
        ?? throw new BusinessRuleException(BusinessErrors.JogoNaoEncontrado);

    private static void ValidarValores(Jogo jogo)
    {
        if (string.IsNullOrWhiteSpace(jogo.Nome) || jogo.Preco <= 0 || jogo.Estoque < 0 ||
            jogo.AnoLancamento < 1970 || jogo.AnoLancamento > 2100)
            throw new BusinessRuleException(BusinessErrors.ValoresJogoInvalidos);
    }

    private async Task ValidarReferenciasAsync(Jogo jogo, IReadOnlyCollection<int> idsGeneros)
    {
        if (await repositorio.Plataforma.BuscarPorIdAsync(jogo.IdPlataforma) is null)
            throw new BusinessRuleException(BusinessErrors.PlataformaInexistente);
        var condicoes = await repositorio.CondicaoJogo.ListarAsync();
        if (!condicoes.Any(condicao => condicao.Id == jogo.IdCondicaoJogo))
            throw new BusinessRuleException(BusinessErrors.CondicaoInexistente);
        var generos = await repositorio.Genero.ListarAsync();
        if (idsGeneros.Count == 0 || idsGeneros.Except(generos.Select(genero => genero.Id)).Any())
            throw new BusinessRuleException(BusinessErrors.GeneroInexistente);
    }

    private async Task<List<JogoDetalheServiceModel>> MontarDetalhesAsync(List<Jogo> jogos)
    {
        // Quatro consultas de apoio por página, independentemente da quantidade de jogos.
        var plataformas = await repositorio.Plataforma.ListarAsync();
        var condicoes = await repositorio.CondicaoJogo.ListarAsync();
        var generos = await repositorio.Genero.ListarAsync();
        var vinculos = await repositorio.JogoGenero.ListarPorJogosAsync(jogos.Select(jogo => jogo.Id).ToArray());
        var generosPorJogo = (from vinculo in vinculos
                             join genero in generos on vinculo.IdGenero equals genero.Id
                             orderby genero.Nome
                             select new { vinculo.IdJogo, Genero = genero })
                            .ToLookup(item => item.IdJogo, item => item.Genero);
        return (from jogo in jogos
                join plataforma in plataformas on jogo.IdPlataforma equals plataforma.Id
                join condicao in condicoes on jogo.IdCondicaoJogo equals condicao.Id
                select new JogoDetalheServiceModel
                {
                    Jogo = jogo, NomePlataforma = plataforma.Nome,
                    DescricaoCondicao = condicao.Descricao, Generos = generosPorJogo[jogo.Id].ToList()
                }).ToList();
    }
}
