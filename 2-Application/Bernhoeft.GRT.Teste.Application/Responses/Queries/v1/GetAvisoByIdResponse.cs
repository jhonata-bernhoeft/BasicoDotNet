using System.Text.Json.Serialization;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
namespace Bernhoeft.GRT.Teste.Application.Responses.Queries.v1
{
    public class GetAvisoByIdResponse
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Mensagem { get; set; }
        [JsonIgnore]
        public DateTime DataCriacao { get; set; }
        [JsonIgnore]
        public DateTime? DataEdicao { get; set; }
        public string DataCriacaoFormatada => DataCriacao
        .ToLocalTime()
        .ToString("dd/MM/yyyy HH:mm");
        public string? DataEdicaoFormatada => DataEdicao.HasValue
        ? DataEdicao.Value .ToLocalTime()
            .ToString("dd/MM/yyyy HH:mm")
        : null;

        public static implicit operator GetAvisoByIdResponse(AvisoEntity entity) => new()
        {
            Id = entity.Id,
            Titulo = entity.Titulo,
            Mensagem = entity.Mensagem,
            DataCriacao = entity.DataCriacao,
            DataEdicao = entity.DataEdicao
        };
    }
}