using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations;
    public class CreateAvisoCommandValidator : AbstractValidator<CreateAvisoCommand>
    {
        public CreateAvisoCommandValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("O título é obrigatório.")
                .MaximumLength(50).WithMessage("O título deve ter no máximo 50 caracteres.");

            RuleFor(x => x.Mensagem)
                .NotEmpty().WithMessage("A mensagem é obrigatória.")
                .MaximumLength(500).WithMessage("A mensagem deve ter no máximo 500 caracteres.");
        }
    }