using Moq;
using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
namespace RetroGames.WebApi.UnitTests;

public class JogoServiceTests
{
    private readonly Mock<IJogoRepository> jogos = new();
    private readonly Mock<IJogoGeneroRepository> vinculos = new();
    private readonly Mock<IPlataformaRepository> plataformas = new();
    private readonly Mock<IGeneroRepository> generos = new();
    private readonly Mock<ICondicaoJogoRepository> condicoes = new();
    private readonly JogoService servico;
    public JogoServiceTests()
    {
        var conjunto = new Mock<IRepositorySet>();
        conjunto.SetupGet(r => r.Jogo).Returns(jogos.Object);
        conjunto.SetupGet(r => r.JogoGenero).Returns(vinculos.Object);
        conjunto.SetupGet(r => r.Plataforma).Returns(plataformas.Object);
        conjunto.SetupGet(r => r.Genero).Returns(generos.Object);
        conjunto.SetupGet(r => r.CondicaoJogo).Returns(condicoes.Object);
        plataformas.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        plataformas.Setup(r => r.ListarAsync()).ReturnsAsync([new() { Id = 1, Nome = "NES" }]);
        generos.Setup(r => r.ListarAsync()).ReturnsAsync([new() { Id = 1, Nome = "Aventura" }]);
        condicoes.Setup(r => r.ListarAsync()).ReturnsAsync([new() { Id = 1, Descricao = "Novo" }]);
        vinculos.Setup(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyCollection<int>>())).ReturnsAsync([new() { IdJogo = 1, IdGenero = 1 }]);
        servico = new(conjunto.Object);
    }
    private static Jogo Valido() => new() { Id = 1, Nome = " Jogo ", Preco = 10, Estoque = 1, AnoLancamento = 1990, IdPlataforma = 1, IdCondicaoJogo = 1, Ativo = true };
    [Theory]
    [InlineData(1)]
    [InlineData(20)]
    public async Task DetalhesUsamNumeroFixoDeConsultas(int quantidade)
    {
        var lista = Enumerable.Range(1, quantidade).Select(id => { var jogo = Valido(); jogo.Id = id; return jogo; }).ToList();
        jogos.Setup(r => r.ListarAsync(null, null, null, false, 1, 12)).ReturnsAsync((lista, quantidade));
        var resultado = await servico.ListarAsync(new());
        Assert.Equal(quantidade, resultado.Jogos.Count);
        Assert.Equal("NES", resultado.Jogos[0].NomePlataforma);
        Assert.Equal("Aventura", resultado.Jogos[0].Generos.Single().Nome);
        plataformas.Verify(r => r.ListarAsync(), Times.Once);
        condicoes.Verify(r => r.ListarAsync(), Times.Once);
        generos.Verify(r => r.ListarAsync(), Times.Once);
        vinculos.Verify(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyCollection<int>>()), Times.Once);
        plataformas.Verify(r => r.BuscarPorIdAsync(It.IsAny<int>()), Times.Never);
    }
    [Theory]
    [InlineData(1)]
    [InlineData(99)]
    public async Task FiltroGeneroEnviaIdsSemPaginarEmMemoria(int genero)
    {
        vinculos.Setup(r => r.ListarTodosAsync()).ReturnsAsync([new() { IdJogo = 1, IdGenero = 1 }]);
        jogos.Setup(r => r.ListarAsync("Jogo", 1, It.IsAny<IReadOnlyCollection<int>>(), false, 2, 5)).ReturnsAsync((new List<Jogo>(), 0));
        await servico.ListarAsync(new() { Busca = "Jogo", IdPlataforma = 1, IdGenero = genero, Pagina = 2, TamanhoPagina = 5 });
        jogos.Verify(r => r.ListarAsync("Jogo", 1, It.Is<IReadOnlyCollection<int>>(ids => genero == 1 ? ids.SequenceEqual(new[] { 1 }) : ids.Count == 0), false, 2, 5), Times.Once);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DetalheAusenteOuInativoRetornaErro10(bool inativo)
    {
        if (inativo) jogos.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Jogo { Id = 1, Ativo = false });
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.BuscarPorIdAsync(1));
        Assert.Equal(103, erro.Erro.Code);
    }
    [Theory]
    [InlineData(104)]
    [InlineData(105)]
    [InlineData(106)]
    public async Task ReferenciasInvalidasNaoGravam(int codigo)
    {
        var jogo = Valido();
        if (codigo == 104) jogo.IdPlataforma = 99;
        if (codigo == 105) jogo.IdCondicaoJogo = 99;
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.InserirAsync(jogo, codigo == 106 ? [99] : [1]));
        Assert.Equal(codigo, erro.Erro.Code);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, erro.Erro.Status);
        jogos.Verify(r => r.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }
    [Fact]
    public async Task GenerosVaziosSaoRecusados()
    {
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.InserirAsync(Valido(), []));
        Assert.Equal(106, erro.Erro.Code);
    }
    [Theory]
    [InlineData(0, 1, 1990)]
    [InlineData(10, -1, 1990)]
    [InlineData(10, 1, 1969)]
    [InlineData(10, 1, 2101)]
    public async Task ValoresInvalidosNaoGravam(decimal preco, int estoque, int ano)
    {
        var jogo = Valido(); jogo.Preco = preco; jogo.Estoque = estoque; jogo.AnoLancamento = ano;
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.InserirAsync(jogo, [1]));
        Assert.Equal(3, erro.Erro.Code);
        jogos.Verify(r => r.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TransacaoInsereJogoEVinculosEReverteQuandoFalha(bool falhar)
    {
        Transaction? transacao = null;
        jogos.Setup(r => r.InserirAsync(It.IsAny<Jogo>())).Returns((Jogo jogo) =>
        {
            Assert.NotNull(Transaction.Current);
            transacao = Transaction.Current.Clone();
            Assert.Equal("Jogo", jogo.Nome);
            Assert.True(jogo.Ativo);
            Assert.Equal(DateTimeKind.Utc, jogo.Cadastro.Kind);
            return Task.FromResult(15);
        });
        vinculos.Setup(r => r.InserirAsync(15, It.IsAny<IReadOnlyCollection<int>>())).Returns((int id, IReadOnlyCollection<int> ids) =>
        {
            Assert.Equal(transacao!.TransactionInformation.LocalIdentifier, Transaction.Current!.TransactionInformation.LocalIdentifier);
            Assert.Single(ids);
            return falhar ? Task.FromException(new InvalidOperationException("Falha simulada")) : Task.CompletedTask;
        });
        if (falhar) await Assert.ThrowsAsync<InvalidOperationException>(() => servico.InserirAsync(Valido(), [1, 1]));
        else Assert.Equal(15, (await servico.InserirAsync(Valido(), [1, 1])).Id);
        Assert.Equal(falhar ? TransactionStatus.Aborted : TransactionStatus.Committed, transacao!.TransactionInformation.Status);
        transacao.Dispose();
    }
    [Fact]
    public async Task AlterarPreservaCadastroESituacaoESubstituiVinculos()
    {
        var atual = Valido(); atual.Ativo = false; atual.Cadastro = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        jogos.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(atual);
        var ordem = new List<string>();
        jogos.Setup(r => r.AlterarAsync(It.IsAny<Jogo>())).Callback((Jogo jogo) =>
        {
            Assert.NotNull(Transaction.Current);
            Assert.False(jogo.Ativo);
            Assert.Equal(atual.Cadastro, jogo.Cadastro);
            ordem.Add("jogo");
        }).Returns(Task.CompletedTask);
        vinculos.Setup(r => r.RemoverPorJogoAsync(1)).Callback(() => ordem.Add("remover")).Returns(Task.CompletedTask);
        vinculos.Setup(r => r.InserirAsync(1, It.IsAny<IReadOnlyCollection<int>>())).Callback(() => ordem.Add("inserir")).Returns(Task.CompletedTask);
        await servico.AlterarAsync(Valido(), [1]);
        Assert.Equal(new[] { "jogo", "remover", "inserir" }, ordem);
    }
    [Fact]
    public async Task DesativarPreservaVinculos()
    {
        jogos.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(Valido());
        await servico.DesativarAsync(1);
        jogos.Verify(r => r.DesativarAsync(1), Times.Once);
        vinculos.Verify(r => r.RemoverPorJogoAsync(It.IsAny<int>()), Times.Never);
    }
    [Theory]
    [InlineData(0, 12)]
    [InlineData(1, 0)]
    [InlineData(int.MaxValue, int.MaxValue)]
    public async Task PaginacaoInvalidaNaoConsultaBanco(int pagina, int tamanho)
    {
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.ListarAsync(new() { Pagina = pagina, TamanhoPagina = tamanho }));
        Assert.Equal(3, erro.Erro.Code);
        jogos.VerifyNoOtherCalls();
    }
}
