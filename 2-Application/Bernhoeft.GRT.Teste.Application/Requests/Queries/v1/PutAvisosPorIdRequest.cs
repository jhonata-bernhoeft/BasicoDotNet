using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Queries.v1
{
    public class PutAvisosPorIdRequest : IRequest<IOperationResult<GetAvisosResponse>>
    {
        public int id { get; set; }
        public string mensagem { get; set; }
    }
}