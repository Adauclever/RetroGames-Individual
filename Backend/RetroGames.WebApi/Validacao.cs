using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RetroGames.WebApi.ApiModels;
using RetroGames.Services;
namespace RetroGames.WebApi;

public class PlataformaValidator<T> : AbstractValidator<T> where T : InserirPlataformaRequestApiModel
{
    public PlataformaValidator()
    {
        RuleFor(p => p.Nome).NotEmpty().MaximumLength(80);
        RuleFor(p => p.Fabricante).NotEmpty().MaximumLength(80);
        RuleFor(p => p.AnoLancamento).InclusiveBetween(1970, 2100);
    }
}
public class InserirPlataformaValidator : PlataformaValidator<InserirPlataformaRequestApiModel>;
public class AlterarPlataformaValidator : PlataformaValidator<AlterarPlataformaRequestApiModel>;
public class JogoValidator<T> : AbstractValidator<T> where T : InserirJogoRequestApiModel
{
    public JogoValidator()
    {
        RuleFor(j => j.Nome).NotEmpty().MaximumLength(120);
        RuleFor(j => j.AnoLancamento).InclusiveBetween(1970, 2100);
        RuleFor(j => j.Preco).GreaterThan(0).PrecisionScale(10, 2, true);
        RuleFor(j => j.Estoque).GreaterThanOrEqualTo(0);
        RuleFor(j => j.IdPlataforma).GreaterThan(0);
        RuleFor(j => j.IdCondicaoJogo).GreaterThan(0);
        RuleFor(j => j.IdsGeneros).NotEmpty();
        RuleForEach(j => j.IdsGeneros).GreaterThan(0);
    }
}
public class InserirJogoValidator : JogoValidator<InserirJogoRequestApiModel>;
public class AlterarJogoValidator : JogoValidator<AlterarJogoRequestApiModel>;
public class LoginValidator : AbstractValidator<LoginRequestApiModel>
{
    public LoginValidator() { RuleFor(x => x.Email).NotEmpty().EmailAddress(); RuleFor(x => x.Senha).NotEmpty(); }
}
public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext contexto, ActionExecutionDelegate proximo)
    {
        foreach (var valor in contexto.ActionArguments.Values.OfType<object>())
        {
            var tipo = typeof(IValidator<>).MakeGenericType(valor.GetType());
            if (contexto.HttpContext.RequestServices.GetService(tipo) is not IValidator validator) continue;
            var resultado = await validator.ValidateAsync(new ValidationContext<object>(valor));
            if (resultado.IsValid) continue;
            var erros = resultado.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage));
            contexto.Result = new BadRequestObjectResult(new Envelope(3, erros, ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage));
            return;
        }
        await proximo();
    }
}
