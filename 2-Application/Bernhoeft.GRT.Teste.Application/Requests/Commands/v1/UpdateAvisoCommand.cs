using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1
{
    public class UpdateAvisoCommand : IRequest<IOperationResult<UpdateAvisoResponse>>
    {
        public int Id { get; set; }
        public string Mensagem { get; set; }
    }
}

