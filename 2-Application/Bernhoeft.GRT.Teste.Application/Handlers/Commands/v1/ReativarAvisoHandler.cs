using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.EntityFramework.Domain.Interfaces;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class ReativarAvisoHandler : IRequestHandler<ReativarAvisoRequest, IOperationResult<bool>>
    {
        private readonly IServiceProvider _serviceProvider;
        private IContext _context => _serviceProvider.GetRequiredService<IContext>();
        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public ReativarAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<bool>> Handle(ReativarAvisoRequest request, CancellationToken cancellationToken)
        {
            var entity = await _avisoRepository.ObterPorIdIgnorandoFiltrosAsync(request.Id, cancellationToken);

            if (entity == null)
                return OperationResult<bool>.ReturnNotFound();

            if (entity.Ativo)
                return OperationResult<bool>.ReturnBadRequest().AddMessage("O aviso já está ativo.");

            entity.Ativo = true;
            entity.DataAtualizacao = DateTime.Now;

            _avisoRepository.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return OperationResult<bool>.ReturnOk(true);
        }
    }
}