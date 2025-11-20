using System;
using System.Collections.Generic;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.EntityFramework.Domain.Interfaces;
using Bernhoeft.GRT.Core.Enums;
using Bernhoeft.GRT.Core.Extensions;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Queries.v1
{
    public class PutAvisosPorIdHandler : IRequestHandler<PutAvisosPorIdRequest, IOperationResult<GetAvisosResponse>>
    {
        private readonly IServiceProvider _serviceProvider;

        private IContext _context => _serviceProvider.GetRequiredService<IContext>();
        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public PutAvisosPorIdHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<GetAvisosResponse>> Handle(PutAvisosPorIdRequest request, CancellationToken cancellationToken)
        {
            var entity = await _avisoRepository.ObterAvisosPorIdAsync(request.id, TrackingBehavior.Default, cancellationToken);
            if (entity != null)
            {
                entity.Mensagem = request.mensagem;
                entity.DataAtualizacao = DateTime.UtcNow;
                _avisoRepository.Update(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
            return OperationResult<GetAvisosResponse>.ReturnOk((GetAvisosResponse)entity);
        }
    }
}