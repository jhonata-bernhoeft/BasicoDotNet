using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations
{
    public class ReativarAvisoValidator : AbstractValidator<ReativarAvisoRequest>
    {
        public ReativarAvisoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id inválido.");
        }
    }
}