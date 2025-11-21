using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands;

public class CreateAvisoRequest : IRequest<IOperationResult<CreateAvisoResponse>>
{
    public string Titulo { get; set; }
    public string Mensagem { get; set; }
}