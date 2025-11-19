namespace Bernhoeft.GRT.Teste.IntegrationTests.Models
{
    public class ResponseWrapper<T>
    {
        public T Dados { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}