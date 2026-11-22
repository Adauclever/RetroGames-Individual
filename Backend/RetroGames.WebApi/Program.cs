using FluentValidation;
using RetroGames.WebApi;
using Microsoft.AspNetCore.Mvc;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Middlewares;

// Carregar antes de construir a configuração permite mapear __ para : nas variáveis.
DotNetEnv.Env.TraversePath().Load();
var construtor = WebApplication.CreateBuilder(args);
var conexao = construtor.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(conexao))
    throw new InvalidOperationException("Configure ConnectionStrings__Default no arquivo .env da raiz do repositório.");

construtor.Services.AddRepositorios(conexao).AddServicosDeNegocio();
construtor.Services.AddValidatorsFromAssemblyContaining<Program>();
construtor.Services.AddControllers(o => o.Filters.Add<FluentValidationFilter>()).ConfigureApiBehaviorOptions(opcoes =>
{
    opcoes.InvalidModelStateResponseFactory = contexto => new BadRequestObjectResult(
        new RetroGamesResponseApiModel<Dictionary<string, string[]>>
        {
            ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
            ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage,
            Data = contexto.ModelState.Where(item => item.Value?.Errors.Count > 0)
                .ToDictionary(item => item.Key, item => item.Value!.Errors.Select(_ => "Valor inválido para este campo.").ToArray())
        });
});
construtor.Services.AddOpenApi();
construtor.Services.AddExceptionHandler<GlobalExceptionHandler>();
construtor.Services.AddProblemDetails();

var aplicacao = construtor.Build();
aplicacao.UseExceptionHandler();
if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi();
    aplicacao.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1"));
}
aplicacao.MapControllers();
aplicacao.Run();
