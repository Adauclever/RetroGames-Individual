using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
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

construtor.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
construtor.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();
construtor.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
construtor.Services.AddHttpContextAccessor();
construtor.Services.AddScoped<IUsuarioAtualService, UsuarioAtualService>();
construtor.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = "retrogames.sessao";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.ExpireTimeSpan = TimeSpan.FromHours(2);
    o.SlidingExpiration = true;
    o.Events.OnRedirectToLogin = c => Responder(c.HttpContext, 401, ResponseCodes.NAO_AUTENTICADO);
    o.Events.OnRedirectToAccessDenied = c => Responder(c.HttpContext, 403, ResponseCodes.ACESSO_NEGADO);
});

construtor.Services.AddAuthorization(o =>
{
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    o.AddPolicy("SomenteAdministrador", p => p.RequireRole(Perfis.Administrador));
});
var aplicacao = construtor.Build();
using (var escopo = aplicacao.Services.CreateScope())
{
    await escopo.ServiceProvider.GetRequiredService<IAutenticacaoService>().GarantirAdministradorInicialAsync(construtor.Configuration["AdminInicial:Email"], construtor.Configuration["AdminInicial:Senha"]);
}
aplicacao.UseExceptionHandler();
aplicacao.UseAuthentication();
if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi().AllowAnonymous();
    aplicacao.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1"));
}
aplicacao.UseAuthorization();
aplicacao.MapControllers();
aplicacao.Run();

static Task Responder(HttpContext contexto,int status,(int Code,string DefaultMessage) erro)
{
    contexto.Response.StatusCode=status;
    return contexto.Response.WriteAsJsonAsync(new Envelope(erro.Code,null,erro.DefaultMessage));
}
