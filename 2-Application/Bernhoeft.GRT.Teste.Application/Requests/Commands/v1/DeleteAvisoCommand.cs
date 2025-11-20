using MediatR;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
    public class DeleteAvisoCommand : IRequest<IOperationResult<DeleteAvisoResponse>>
    {
        public int Id { get; set; }
    }