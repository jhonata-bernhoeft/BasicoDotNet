using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class DeleteAvisoHandler : IRequestHandler<DeleteAvisoCommand, IOperationResult<DeleteAvisoResponse>>
    {
        private readonly IServiceProvider _serviceProvider;
        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public DeleteAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<DeleteAvisoResponse>> Handle(DeleteAvisoCommand request, CancellationToken cancellationToken)
        {
            var aviso = await _avisoRepository.ObterPorIdAsync(request.Id, cancellationToken);

            if (aviso is null || !aviso.Ativo)
                return OperationResult<DeleteAvisoResponse>.ReturnNotFound();

            aviso.Ativo = false;
            aviso.DataEdicao = DateTime.UtcNow;

            await _avisoRepository.AtualizarAsync(aviso, cancellationToken);

            return OperationResult<DeleteAvisoResponse>.ReturnOk(new DeleteAvisoResponse
            {
                Id = aviso.Id,
            });
        }
    }
}