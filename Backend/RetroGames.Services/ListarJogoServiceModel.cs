namespace RetroGames.Services;

public class ListarJogoServiceModel
{
    public bool IncluirInativos { get; set; }
    public string? Busca { get; set; }
    public int? IdPlataforma { get; set; }
    public int? IdGenero { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 12;
}
