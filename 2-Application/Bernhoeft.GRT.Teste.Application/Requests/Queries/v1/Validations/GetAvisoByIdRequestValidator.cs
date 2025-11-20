using FluentValidation;
using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;

public class GetAvisoByIdRequestValidator : AbstractValidator<GetAvisoByIdRequest>
{
    public GetAvisoByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("O Id deve ser maior que zero.");
    }
}