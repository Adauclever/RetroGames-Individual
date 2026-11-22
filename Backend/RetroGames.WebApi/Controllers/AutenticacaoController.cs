using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.Repository;
using RetroGames.WebApi.ApiModels;
namespace RetroGames.WebApi;

[ApiController, Route("api/[controller]")]
public class AutenticacaoController(IAutenticacaoService autenticacao) : ControllerBase
{
    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequestApiModel dados)
    {
        var u = await autenticacao.AutenticarAsync(dados.Email, dados.Senha);
        if (u is null) return Unauthorized(new Envelope(6, null, ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage));
        var perfil = u.IdPerfil == 1 ? Perfis.Administrador : Perfis.Cliente;
        var identidade = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()), new Claim(ClaimTypes.Name, u.Nome), new Claim(ClaimTypes.Email, u.Email), new Claim(ClaimTypes.Role, perfil) }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identidade));
        return Ok(Envelope.Sucesso(new { u.Id, u.Nome, u.Email, perfil }));
    }
    [HttpPost("logout")]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return Ok(Envelope.Sucesso()); }
    [HttpGet("eu")]
    public IActionResult Eu() => Ok(Envelope.Sucesso(new { id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), nome = User.Identity!.Name, email = User.FindFirstValue(ClaimTypes.Email), perfil = User.FindFirstValue(ClaimTypes.Role) }));
}
public class UsuarioAtualService(IHttpContextAccessor contexto) : IUsuarioAtualService
{
    private ClaimsPrincipal? Usuario => contexto.HttpContext?.User;
    public int? Id => int.TryParse(Usuario?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    public bool Administrador => Usuario?.IsInRole(Perfis.Administrador) == true;
    public bool Logado => Usuario?.Identity?.IsAuthenticated == true;
}
