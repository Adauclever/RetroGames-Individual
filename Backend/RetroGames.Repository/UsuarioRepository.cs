using RetroGames.Model.Model;
namespace RetroGames.Repository;
public interface IUsuarioRepository
{
    Task<Usuario?> Buscar(string? email = null, int? id = null);
    Task<bool> ExisteAdministrador();
    Task Inserir(Usuario usuario);
}
public class UsuarioRepository(RepositoryConfig config) : RepositoryBase(config), IUsuarioRepository
{
    public async Task<Usuario?> Buscar(string? email = null, int? id = null)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var cmd = CriarComando(conexao,"SELECT co_seq_usuario,no_usuario,ds_email,ds_senha_hash,st_ativo,co_perfil,dt_cadastro FROM tb_usuario WHERE ds_email=@email OR co_seq_usuario=@id");
        AdicionarParametro(cmd,"@email",email);
        AdicionarParametro(cmd,"@id",id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? new Usuario {Id=r.GetInt32(0),Nome=r.GetString(1),Email=r.GetString(2),SenhaHash=r.GetString(3),Ativo=r.GetBoolean(4),IdPerfil=r.GetInt32(5),Cadastro=r.GetDateTime(6)} : null;
    }
    public async Task<bool> ExisteAdministrador()
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var cmd = CriarComando(conexao,"SELECT COUNT(*) FROM tb_usuario WHERE co_perfil=1");
        return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
    }
    public async Task Inserir(Usuario usuario)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var cmd = CriarComando(conexao,"INSERT INTO tb_usuario(no_usuario,ds_email,ds_senha_hash,co_perfil,dt_cadastro,st_ativo) VALUES(@nome,@email,@hash,@perfil,UTC_TIMESTAMP(),TRUE)");
        AdicionarParametro(cmd,"@nome",usuario.Nome);
        AdicionarParametro(cmd,"@email",usuario.Email);
        AdicionarParametro(cmd,"@hash",usuario.SenhaHash);
        AdicionarParametro(cmd,"@perfil",usuario.IdPerfil);
        await ExecutarGravacaoAsync(cmd);
    }
}
