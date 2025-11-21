using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations;

public class CreateAvisoRequestValidator : AbstractValidator<CreateAvisoRequest>
{
    public CreateAvisoRequestValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty()
            .WithMessage("O título é obrigatório.")
            .MaximumLength(200)
            .WithMessage("O título não pode exceder 200 caracteres.");

        RuleFor(x => x.Mensagem)
            .NotEmpty()
            .WithMessage("A mensagem é obrigatória.")
            .MaximumLength(1000)
            .WithMessage("A mensagem não pode exceder 1000 caracteres.");
    }
}