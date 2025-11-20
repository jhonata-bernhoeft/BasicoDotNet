using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Api.Validators.v1
{
    public class PutAvisoRequestValidator : AbstractValidator<PutAvisosPorIdRequest>
    {
        public PutAvisoRequestValidator()
        {
            RuleFor(x => x.id)
                .GreaterThan(0)
                .WithMessage("O Id do aviso deve ser maior que zero.");

            RuleFor(x => x.mensagem)
                .NotEmpty()
                .WithMessage("A mensagem do aviso é obrigatória.");
        }
    }
}