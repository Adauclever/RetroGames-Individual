using Microsoft.AspNetCore.Identity;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.UnitTests;

public class RoteirosTests
{
    [Theory]
    [InlineData("usuario@exemplo.test", "segredo", true, true)]
    [InlineData("usuario@exemplo.test", "incorreta", true, false)]
    [InlineData("usuario@exemplo.test", "segredo", false, false)]
    [InlineData("ausente@exemplo.test", "segredo", true, false)]
    public async Task LoginConfereContaAtivaESenha(string email, string senha, bool ativo, bool esperado)
    {
        var usuarios = new Mock<IUsuarioRepository>();
        var hasher = new PasswordHasher<Usuario>();
        var usuario = new Usuario { Id=1, Nome="Cliente", Email="usuario@exemplo.test", Ativo=ativo, IdPerfil=2 };
        usuario.SenhaHash = hasher.HashPassword(usuario, "segredo");
        usuarios.Setup(x => x.Buscar(usuario.Email, null)).ReturnsAsync(usuario);
        var servico = new AutenticacaoService(usuarios.Object, hasher);
        Assert.Equal(esperado, (await servico.AutenticarAsync(email, senha)) is not null);
    }
    [Fact]
    public async Task AdministradorExistentePreservaSenha()
    {
        var usuarios = new Mock<IUsuarioRepository>();
        usuarios.Setup(x => x.ExisteAdministrador()).ReturnsAsync(true);
        await new AutenticacaoService(usuarios.Object, new PasswordHasher<Usuario>()).GarantirAdministradorInicialAsync(null, null);
        usuarios.Verify(x => x.Inserir(It.IsAny<Usuario>()), Times.Never);
    }
    [Fact]
    public void PlataformaInvalidaInformaTresCampos()
    {
        var resultado = new InserirPlataformaValidator().Validate(new InserirPlataformaRequestApiModel("", "", 1900));
        Assert.Equal(3, resultado.Errors.Count);
    }
    [Fact]
    public void JogoRecusaPrecoZeroEstoqueNegativoESemGeneros()
    {
        var resultado = new InserirJogoValidator().Validate(new InserirJogoRequestApiModel("Jogo", "Descrição", 1993, 0, -1, 1, 1, []));
        Assert.Equal(new[] { "Preco", "Estoque", "IdsGeneros" }, resultado.Errors.Select(e => e.PropertyName));
    }
}
