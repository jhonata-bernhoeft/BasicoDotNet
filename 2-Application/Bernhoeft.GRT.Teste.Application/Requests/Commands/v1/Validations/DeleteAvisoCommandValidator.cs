using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations
{
    public class DeleteAvisoCommandValidator : AbstractValidator<DeleteAvisoCommand>
    {
        public DeleteAvisoCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID é obrigatório.")
                .GreaterThan(0).WithMessage("O ID deve ser maior que zero.");
        }
    }
}