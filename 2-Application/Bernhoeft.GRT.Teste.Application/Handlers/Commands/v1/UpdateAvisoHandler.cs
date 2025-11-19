using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.EntityFramework.Domain.Interfaces;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class UpdateAvisoHandler : IRequestHandler<UpdateAvisoRequest, IOperationResult<GetAvisosResponse>>
    {
        private readonly IServiceProvider _serviceProvider;
        private IContext _context => _serviceProvider.GetRequiredService<IContext>();
        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public UpdateAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<GetAvisosResponse>> Handle(UpdateAvisoRequest request, CancellationToken cancellationToken)
        {
            var entity = await _avisoRepository.ObterPorIdAsync(request.Id, cancellationToken: cancellationToken);

            if (entity == null)
                return OperationResult<GetAvisosResponse>.ReturnNotFound();

            entity.Mensagem = request.Mensagem;
            entity.DataAtualizacao = DateTime.Now;

            _avisoRepository.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return OperationResult<GetAvisosResponse>.ReturnOk((GetAvisosResponse)entity);
        }
    }
}