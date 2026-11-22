namespace RetroGames.WebApi.ApiModels;

public record Envelope(int ResponseCode, object? Data, string? ErrorMessage)
{
    public static Envelope Sucesso(object? dados = null) => new(0, dados, null);
}
public record InserirPlataformaRequestApiModel(string Nome, string Fabricante, int AnoLancamento);
public record AlterarPlataformaRequestApiModel(string Nome, string Fabricante, int AnoLancamento) : InserirPlataformaRequestApiModel(Nome, Fabricante, AnoLancamento);
public record InserirJogoRequestApiModel(string Nome, string? Descricao, int AnoLancamento, decimal Preco, int Estoque, int IdPlataforma, int IdCondicaoJogo, List<int> IdsGeneros);
public record AlterarJogoRequestApiModel(string Nome, string? Descricao, int AnoLancamento, decimal Preco, int Estoque, int IdPlataforma, int IdCondicaoJogo, List<int> IdsGeneros, bool Ativo) : InserirJogoRequestApiModel(Nome, Descricao, AnoLancamento, Preco, Estoque, IdPlataforma, IdCondicaoJogo, IdsGeneros);
public record LoginRequestApiModel(string Email, string Senha);
