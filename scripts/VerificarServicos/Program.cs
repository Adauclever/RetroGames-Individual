using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

var diretorio = new DirectoryInfo(Directory.GetCurrentDirectory());
while (diretorio is not null && !File.Exists(Path.Combine(diretorio.FullName, ".env"))) diretorio = diretorio.Parent;
if (diretorio is null) throw new InvalidOperationException("Execute na raiz do repositório com .env configurado.");
var linha = File.ReadLines(Path.Combine(diretorio.FullName, ".env")).Single(l => l.StartsWith("ConnectionStrings__Default="));
var config = new RepositoryConfig { ConnectionString = linha.Split('=', 2)[1].Trim('"') };
var plataformas = new PlataformaRepository(config);
var jogos = new JogoRepository(config);
var vinculos = new JogoGeneroRepository(config);
var generos = new GeneroRepository(config);
var condicoes = new CondicaoJogoRepository(config);
var conjunto = new RepositorySet(plataformas, jogos, vinculos, generos, condicoes);
var servico = new JogoService(conjunto);
var verificacoes = 0;
void Conferir(bool resultado, string mensagem)
{
    if (!resultado) throw new InvalidOperationException(mensagem);
    verificacoes++;
}
var totalAntes = (await jogos.ListarAsync(incluirInativos: true)).Total;
var vinculosAntes = (await vinculos.ListarTodosAsync()).Count;
var original = (await jogos.BuscarPorIdAsync(1))!;
var idsAntes = (await vinculos.ListarPorJogosAsync([1])).Select(v => v.IdGenero).Order().ToArray();
Conferir((await servico.BuscarPorIdAsync(1)).Generos.Any(g => g.Nome == "Ação"), "Acentuação e composição do detalhe.");
// Uma transação externa sem Complete mantém as gravações de sucesso descartáveis.
using (var transacao = new TransactionScope(TransactionScopeOption.Required,
    new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled))
{
    var jogo = await servico.InserirAsync(new Jogo { Nome = "  Verificação de Service  ", Preco = 10, Estoque = 1,
        AnoLancamento = 1990, IdPlataforma = 1, IdCondicaoJogo = 2 }, [1, 7, 7]);
    Conferir(jogo.Id > 0 && jogo.Ativo && jogo.Nome == "Verificação de Service", "Inserção normalizada.");
    Conferir((await vinculos.ListarPorJogosAsync([jogo.Id])).Count == 2, "Gêneros sem repetição.");
    jogo.Nome = "Alterado";
    await servico.AlterarAsync(jogo, [2]);
    Conferir((await servico.BuscarPorIdAsync(jogo.Id)).Generos.Single().Id == 2, "Substituição dos gêneros.");
    await servico.DesativarAsync(jogo.Id);
    Conferir((await jogos.BuscarPorIdAsync(jogo.Id))?.Ativo == false, "Desativação preserva registro.");
}
Conferir((await jogos.ListarAsync(incluirInativos: true)).Total == totalAntes, "Rollback externo do cenário de sucesso.");
// Falha depois de gravar vínculos reais: o próprio Service precisa reverter tudo.
var comFalha = new JogoService(new RepositorySet(plataformas, jogos, new VinculosComFalha(vinculos), generos, condicoes));
try
{
    await comFalha.InserirAsync(new Jogo { Nome = "Falha controlada", Preco = 10, Estoque = 1,
        AnoLancamento = 1990, IdPlataforma = 1, IdCondicaoJogo = 2 }, [1]);
    throw new InvalidOperationException("Era esperada a falha controlada.");
}
catch (FalhaControladaException) { verificacoes++; }
Conferir((await jogos.ListarAsync(incluirInativos: true)).Total == totalAntes, "Inserção parcial não persistiu.");
try
{
    await comFalha.AlterarAsync(new Jogo { Id = 1, Nome = "Não deve persistir", Preco = 10, Estoque = 1,
        AnoLancamento = 1990, IdPlataforma = 1, IdCondicaoJogo = 2 }, [2]);
    throw new InvalidOperationException("Era esperada a falha controlada.");
}
catch (FalhaControladaException) { verificacoes++; }
var restaurado = (await jogos.BuscarPorIdAsync(1))!;
Conferir(restaurado.Nome == original.Nome && restaurado.Preco == original.Preco && restaurado.Estoque == original.Estoque,
    "Rollback da alteração do jogo.");
Conferir((await vinculos.ListarPorJogosAsync([1])).Select(v => v.IdGenero).Order().SequenceEqual(idsAntes),
    "Rollback da substituição dos vínculos.");
Conferir((await vinculos.ListarTodosAsync()).Count == vinculosAntes, "Contagem final preservada.");
Console.WriteLine($"{verificacoes} verificações de Services passaram no MySQL; dados de teste revertidos.");

sealed class FalhaControladaException : Exception { }
sealed class VinculosComFalha(IJogoGeneroRepository original) : IJogoGeneroRepository
{
    public Task<List<JogoGenero>> ListarTodosAsync() => original.ListarTodosAsync();
    public Task<List<JogoGenero>> ListarPorJogosAsync(IReadOnlyCollection<int> ids) => original.ListarPorJogosAsync(ids);
    public Task RemoverPorJogoAsync(int id) => original.RemoverPorJogoAsync(id);
    public async Task InserirAsync(int id, IReadOnlyCollection<int> generos)
    {
        await original.InserirAsync(id, generos);
        throw new FalhaControladaException();
    }
}
