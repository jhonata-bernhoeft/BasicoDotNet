using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.EntityFramework.Domain.Interfaces;
using Bernhoeft.GRT.Core.Enums;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1;

public class CreateAvisoHandler : IRequestHandler<CreateAvisoRequest, IOperationResult<CreateAvisoResponse>>
{
    private readonly IServiceProvider _serviceProvider;
    private IContext _context => _serviceProvider.GetRequiredService<IContext>();
    private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

    public CreateAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task<IOperationResult<CreateAvisoResponse>> Handle(CreateAvisoRequest request, CancellationToken cancellationToken)
    {
        var aviso = new AvisoEntity
        {
            Titulo = request.Titulo,
            Mensagem = request.Mensagem,
            Ativo = true,
            DataCriacao = DateTime.UtcNow
        };

        await _avisoRepository.AddAsync(aviso, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new CreateAvisoResponse
        {
            Id = aviso.Id,
            Titulo = aviso.Titulo,
            Mensagem = aviso.Mensagem,
            DataCriacao = aviso.DataCriacao
        };

        return OperationResult<CreateAvisoResponse>.Return(CustomHttpStatusCode.Created, response);
    }
}