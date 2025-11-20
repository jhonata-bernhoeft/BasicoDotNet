using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using FluentValidation;
using System.Linq;

namespace Bernhoeft.GRT.Teste.Api.Controllers.v1
{
    /// <response code="401">Não Autenticado.</response>
    /// <response code="403">Não Autorizado.</response>
    /// <response code="500">Erro Interno no Servidor.</response>
    [AllowAnonymous]
    [ApiVersion("1.0")]
    [Produces("application/json")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = null)]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = null)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = null)]
    public class AvisosController : RestApiController
    {
        ///<summary>
        /// Cria um novo Aviso.
        /// </summary>
        /// <param titulo="request">Titulo.</param>
        /// <param conteudo="request">Conteudo.</param>
        /// <returns>Resultado da criação do Aviso.</returns>
        /// <response code="201">Aviso criado com sucesso.</response>
        /// <response code="400">Dados Inválidos.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CreateAvisoResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<object> CreateAviso([FromBody]CreateAvisoCommand command, CancellationToken cancellationToken)
            => await Mediator.Send(command, cancellationToken);
        
        ///<summary>
        /// Atualiza um Aviso existente.
        /// </summary>
        /// <param titulo="request">Dados para atualização do Aviso.</param>
        /// <returns>Resultado da atualização do Aviso.</returns>
        /// <response code="200">Aviso atualizado com sucesso.</response>
        /// <response code="400">Dados Inválidos.</response>
        /// <response code="404">Aviso Não Encontrado.</response>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UpdateAvisoResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<object> UpdateAviso([FromBody]UpdateAvisoCommand command, CancellationToken cancellationToken)
            => await Mediator.Send(command, cancellationToken);

        /// <summary>
        /// Retorna um Aviso por ID.
        /// </summary>
        /// <param name="id">Identificador do Aviso.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Aviso.</returns>
        // <response code="200">Sucesso.</response>
        // <response code="400">Dados Inválidos.</response>
        // <response code="404">Aviso Não Encontrado.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetAvisoByIdResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //[JwtAuthorize(Roles = AuthorizationRoles.CONTRACTLAYOUT_SISTEMA_AVISO_PESQUISAR)]
        public async Task<object> GetAviso([FromRoute] int id, CancellationToken cancellationToken)
        {
            try
            {
                return await Mediator.Send(new GetAvisoByIdRequest(id), cancellationToken);
            }
            catch (ValidationException ex)
            {
                var messages = ex.Errors?
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .ToArray();

                if (messages is null || messages.Length == 0)
                    messages = new[] { "Dados inválidos." };

                return BadRequest(new { Mensagens = messages });
            }
        }
        /// <summary>
        /// Retorna Todos os Avisos Cadastrados para Tela de Edição.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns>Lista com Todos os Avisos.</returns>
        /// <response code="200">Sucesso.</response>
        /// <response code="204">Sem Avisos.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IDocumentationRestResult<IEnumerable<GetAvisosResponse>>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<object> GetAvisos(CancellationToken cancellationToken)
            => await Mediator.Send(new GetAvisosRequest(), cancellationToken);

        /// <summary>
        /// Deleta um Aviso por ID.
        /// </summary>
        /// <param name="id">Identificador do Aviso.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Resultado da deleção do Aviso.</returns>
        /// <response code="200">Aviso deletado com sucesso.</response>
        /// <response code="404">Aviso Não Encontrado.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DeleteAvisoResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<object> DeleteAviso([FromRoute] int id, CancellationToken cancellationToken)
            => await Mediator.Send(new DeleteAvisoCommand { Id = id }, cancellationToken);
    }
}
