using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests;
public class PlataformaServiceTests
{
    private static (Mock<IPlataformaRepository> Repositorio, PlataformaService Servico) Preparar()
    {
        var plataforma = new Mock<IPlataformaRepository>();
        var conjunto = new Mock<IRepositorySet>();
        conjunto.SetupGet(repositorio => repositorio.Plataforma).Returns(plataforma.Object);
        return (plataforma, new PlataformaService(conjunto.Object));
    }
    [Fact]
    public async Task BuscarInexistenteRetornaErro7()
    {
        var (_, servico) = Preparar();
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.BuscarPorIdAsync(99));
        Assert.Equal(100, erro.Erro.Code);
    }
    [Fact]
    public async Task InserirNormalizaNomeEDevolveId()
    {
        var (repositorio, servico) = Preparar();
        repositorio.Setup(r => r.InserirAsync(It.IsAny<Plataforma>())).ReturnsAsync(12);
        var resultado = await servico.InserirAsync(new() { Nome = "  NES  " });
        Assert.Equal("NES", resultado.Nome);
        Assert.Equal(12, resultado.Id);
        repositorio.Verify(r => r.ExisteComNomeAsync("NES", null), Times.Once);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DuplicidadeNaConsultaOuNaGravacaoRetornaErro8(bool concorrencia)
    {
        var (repositorio, servico) = Preparar();
        repositorio.Setup(r => r.ExisteComNomeAsync("NES", null)).ReturnsAsync(!concorrencia);
        repositorio.Setup(r => r.InserirAsync(It.IsAny<Plataforma>()))
            .ThrowsAsync(new RegistroDuplicadoException(new Exception("Duplicidade")));
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.InserirAsync(new() { Nome = "NES" }));
        Assert.Equal(101, erro.Erro.Code);
        repositorio.Verify(r => r.InserirAsync(It.IsAny<Plataforma>()), concorrencia ? Times.Once() : Times.Never());
    }
    [Fact]
    public async Task AlterarIgnoraProprioId()
    {
        var (repositorio, servico) = Preparar();
        repositorio.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1, Nome = "NES" });
        await servico.AlterarAsync(new() { Id = 1, Nome = " NES " });
        repositorio.Verify(r => r.ExisteComNomeAsync("NES", 1), Times.Once);
        repositorio.Verify(r => r.AlterarAsync(It.Is<Plataforma>(p => p.Nome == "NES")), Times.Once);
    }
    [Fact]
    public async Task AlterarTraduzDuplicidadeConcorrente()
    {
        var (repositorio, servico) = Preparar();
        repositorio.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        repositorio.Setup(r => r.AlterarAsync(It.IsAny<Plataforma>())).ThrowsAsync(new RegistroDuplicadoException(new Exception()));
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.AlterarAsync(new() { Id = 1, Nome = "NES" }));
        Assert.Equal(101, erro.Erro.Code);
    }
    [Fact]
    public async Task ExcluirComJogosRetornaErro9SemGravar()
    {
        var (repositorio, servico) = Preparar();
        repositorio.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        repositorio.Setup(r => r.PossuiJogosAsync(1)).ReturnsAsync(true);
        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() => servico.ExcluirAsync(1));
        Assert.Equal(102, erro.Erro.Code);
        repositorio.Verify(r => r.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }
    [Fact]
    public async Task ExcluirSemJogosChamaRepositorio()
    {
        var (repositorio, servico) = Preparar();
        repositorio.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        await servico.ExcluirAsync(1);
        repositorio.Verify(r => r.ExcluirAsync(1), Times.Once);
    }
}
