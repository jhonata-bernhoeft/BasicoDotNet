using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
    public class GetAvisoByIdRequest : IRequest<IOperationResult<GetAvisoByIdResponse>>
    {
        [FromRoute]
        public int Id { get; set; }
        public GetAvisoByIdRequest() { }
        public GetAvisoByIdRequest(int id)
        {
            Id = id;
        }
    }