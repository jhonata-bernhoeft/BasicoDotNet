using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Api.Validators.v1
{
    public class GetAvisoRequestValidator : AbstractValidator<GetAvisosPorIdRequest>
    {
        public GetAvisoRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("O Id do aviso deve ser maior que zero.");
        }
    }
}