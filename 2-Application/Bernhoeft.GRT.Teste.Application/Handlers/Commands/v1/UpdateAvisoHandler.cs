using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;


namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class UpdateAvisoHandler : IRequestHandler<UpdateAvisoCommand, IOperationResult<UpdateAvisoResponse>>
    {
        private readonly IServiceProvider _serviceProvider;
        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public UpdateAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<UpdateAvisoResponse>> Handle(UpdateAvisoCommand request, CancellationToken cancellationToken)
        {
            var aviso = await _avisoRepository.ObterPorIdAsync(request.Id, cancellationToken);

            if (aviso is null || !aviso.Ativo)
                return OperationResult<UpdateAvisoResponse>.ReturnNotFound();

            aviso.Mensagem = request.Mensagem;
            aviso.DataEdicao = DateTime.UtcNow;

            await _avisoRepository.AtualizarAsync(aviso, cancellationToken);

            var response = new UpdateAvisoResponse
            {
                Id = aviso.Id,
                Ativo = aviso.Ativo,
                Titulo = aviso.Titulo,
                Mensagem = aviso.Mensagem
            };

            return OperationResult<UpdateAvisoResponse>.ReturnOk(response);
        }
    }
}