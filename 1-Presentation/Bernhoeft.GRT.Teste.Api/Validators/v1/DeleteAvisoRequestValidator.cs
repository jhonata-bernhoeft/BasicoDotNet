using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Api.Validators.v1
{
    public class DeleteAvisoRequestValidator : AbstractValidator<DeleteAvisosPorIdRequest>
    {
        public DeleteAvisoRequestValidator()
        {
            RuleFor(x => x.id)
                .GreaterThan(0)
                .WithMessage("O Id do aviso deve ser maior que zero.");
        }
    }
}