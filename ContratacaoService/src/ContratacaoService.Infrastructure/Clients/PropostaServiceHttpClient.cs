using System.Text.Json;
using ContratacaoService.Application.Ports;

namespace ContratacaoService.Infrastructure.Clients;

public class PropostaServiceHttpClient : IPropostaServiceClient
{
    private readonly HttpClient _httpClient;

    public PropostaServiceHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PropostaStatusDto?> ObterStatusPropostaAsync(Guid propostaId)
    {
        var url = $"/api/propostas/{propostaId}";

        try
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            var proposta = JsonSerializer.Deserialize<PropostaResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (proposta == null)
                return null;

            return new PropostaStatusDto(proposta.Id, proposta.Status);
        }
        catch
        {
            return null;
        }
    }

    private class PropostaResponse
    {
        public Guid Id { get; set; }
        public int Status { get; set; }
    }
}

