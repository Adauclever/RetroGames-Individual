using RetroGames.WebApi.Configuration;

DotNetEnv.Env.TraversePath().Load();
var construtor = WebApplication.CreateBuilder(args);
var conexao = construtor.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(conexao))
    throw new InvalidOperationException("Configure ConnectionStrings__Default no arquivo .env da raiz do repositório.");
construtor.Services.AddRepositorios(conexao).AddServicosDeNegocio();
construtor.Services.AddControllers();
construtor.Services.AddOpenApi();
var aplicacao = construtor.Build();
if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi();
    aplicacao.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1"));
}
aplicacao.MapControllers();
aplicacao.Run();
