using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;

namespace Bernhoeft.GRT.Teste.Application.Responses.Commands.v1
{
    public class DeleteAvisoResponse
    {
        public int Id { get; set; }
        public bool Removido { get; set; } = true;
        public string Titulo { get; set; }
        public string Mensagem { get; set; }

        public static implicit operator DeleteAvisoResponse(AvisoEntity entity) => new()
        {
            Id = entity.Id,
            Removido = true,
            Titulo = entity.Titulo,
            Mensagem = entity.Mensagem
        };
    }
}