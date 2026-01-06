using PropostaService.Domain.Entities;

namespace PropostaService.Application.Services;

public interface IPropostaService
{
    Task<Proposta> CriarPropostaAsync(string nomeSegurado, string documentoSegurado, decimal valorPremio);
    Task<IEnumerable<Proposta>> ListarPropostasAsync();
    Task<Proposta?> ObterPropostaPorIdAsync(Guid id);
    Task<Proposta?> AlterarStatusPropostaAsync(Guid id, StatusProposta novoStatus);
    Task<bool> DeletarPropostaAsync(Guid id);
}

