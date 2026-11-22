using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Repository;
namespace RetroGames.Services;

public static class Perfis { public const string Administrador = "Administrador", Cliente = "Cliente"; }
public interface IUsuarioAtualService { int? Id { get; } bool Administrador { get; } bool Logado { get; } }
public interface IAutenticacaoService
{
    Task<Usuario?> AutenticarAsync(string email, string senha);
    Task GarantirAdministradorInicialAsync(string? email, string? senha);
}
public class AutenticacaoService(IUsuarioRepository usuarios, IPasswordHasher<Usuario> hasher) : IAutenticacaoService
{
    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        var u = await usuarios.Buscar(email.Trim());
        if (u is null || !u.Ativo) return null;
        return hasher.VerifyHashedPassword(u, u.SenhaHash, senha) == PasswordVerificationResult.Failed ? null : u;
    }
    public async Task GarantirAdministradorInicialAsync(string? email, string? senha)
    {
        if (await usuarios.ExisteAdministrador()) return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha) || senha == "SUA_SENHA") throw new InvalidOperationException("Configure o administrador inicial no .env.");
        var u = new Usuario { Nome = "Administrador", Email = email.Trim(), Ativo = true, IdPerfil = 1 };
        try { u.SenhaHash = hasher.HashPassword(u, senha); await usuarios.Inserir(u); }
        catch (RegistroDuplicadoException) { if (!await usuarios.ExisteAdministrador()) throw; }
    }
}
