using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using Bernhoeft.GRT.Teste.IntegrationTests.Fixtures;
using Bernhoeft.GRT.Teste.IntegrationTests.Models;
using Bogus;
using FluentAssertions;
using Xunit;

namespace Bernhoeft.GRT.Teste.IntegrationTests.Controllers.v1
{
    public class AvisosControllerTests : IClassFixture<BernhoeftApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly Faker _faker;
        private readonly JsonSerializerOptions _jsonOptions;

        public AvisosControllerTests(BernhoeftApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _faker = new Faker("pt_BR");
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        [Fact(DisplayName = "Deve realizar o fluxo completo de CRUD do Aviso")]
        public async Task Deve_Realizar_CRUD_Completo()
        {
            // 1. Criação
            var avisoCriado = await ExecutarCriacaoDeAviso();

            // 2. Busca
            await ExecutarBuscaPorId(avisoCriado.Id, avisoCriado.Titulo);

            // 3. Edição
            await ExecutarAtualizacaoDoAviso(avisoCriado.Id);

            // 4. Exclusão
            await ExecutarExclusaoDoAviso(avisoCriado.Id);

            // 5. Verificação da Exclusão
            await VerificarSeAvisoFoiRemovido(avisoCriado.Id);

            // 6. Verificação na Lixeira
            await VerificarSeAvisoEstaNaLixeira(avisoCriado.Id);

            // 7. Reativação
            await ExecutarReativacaoDoAviso(avisoCriado.Id);

            // 8. Verificação final
            await ExecutarBuscaPorId(avisoCriado.Id, avisoCriado.Titulo);
        }

        #region Passos do Cenário

        private async Task<GetAvisosResponse> ExecutarCriacaoDeAviso()
        {
            var request = new CreateAvisoRequest
            {
                Titulo = _faker.Company.CompanyName(),
                Mensagem = _faker.Lorem.Paragraph()
            };

            var response = await _client.PostAsJsonAsync("/api/v1/avisos", request);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ResponseWrapper<GetAvisosResponse>>(_jsonOptions);
            var dados = result?.Dados;

            dados.Should().NotBeNull("o retorno da criação não pode ser nulo.");
            dados.Id.Should().BeGreaterThan(0);
            dados.Titulo.Should().Be(request.Titulo);

            return dados;
        }

        private async Task ExecutarBuscaPorId(int id, string tituloEsperado)
        {
            var response = await _client.GetAsync($"/api/v1/avisos/{id}");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ResponseWrapper<GetAvisosResponse>>(_jsonOptions);
            result.Dados.Id.Should().Be(id);
            result.Dados.Titulo.Should().Be(tituloEsperado);
        }

        private async Task ExecutarAtualizacaoDoAviso(int id)
        {
            var request = new UpdateAvisoRequest
            {
                Id = id,
                Mensagem = "Mensagem Editada via Teste Integrado"
            };

            var response = await _client.PutAsJsonAsync($"/api/v1/avisos/{id}", request);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ResponseWrapper<GetAvisosResponse>>(_jsonOptions);
            result.Dados.Mensagem.Should().Be(request.Mensagem);
        }

        private async Task ExecutarExclusaoDoAviso(int id)
        {
            var response = await _client.DeleteAsync($"/api/v1/avisos/{id}");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        private async Task VerificarSeAvisoFoiRemovido(int id)
        {
            var response = await _client.GetAsync($"/api/v1/avisos/{id}");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        private async Task VerificarSeAvisoEstaNaLixeira(int id)
        {
            var response = await _client.GetAsync("/api/v1/avisos/inativos");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ResponseWrapper<IEnumerable<GetAvisosResponse>>>(_jsonOptions);

            var itemNaLixeira = result.Dados.FirstOrDefault(x => x.Id == id);
            itemNaLixeira.Should().NotBeNull("o aviso deletado deve aparecer na lista de inativos.");
            itemNaLixeira.Ativo.Should().BeFalse();
        }

        private async Task ExecutarReativacaoDoAviso(int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, $"/api/v1/avisos/{id}/reativar");

            var response = await _client.SendAsync(request);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ResponseWrapper<bool>>(_jsonOptions);
            result.Dados.Should().BeTrue("a reativação deve retornar true.");
        }

        #endregion
    }
}