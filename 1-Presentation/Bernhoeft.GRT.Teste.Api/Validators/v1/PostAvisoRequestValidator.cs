using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Api.Validators.v1
{
    public class PostAvisoRequestValidator : AbstractValidator<PostAvisosRequest>
    {
        public PostAvisoRequestValidator()
        {
            RuleFor(x => x.titulo)
                .NotEmpty()
                .WithMessage("O título do aviso é obrigatório.");

            RuleFor(x => x.mensagem)
                .NotEmpty()
                .WithMessage("A mensagem do aviso é obrigatória.");
        }
    }
}