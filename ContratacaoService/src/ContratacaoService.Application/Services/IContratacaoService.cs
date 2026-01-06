using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Application.Services;

public interface IContratacaoService
{
    Task<Contratacao> ContratarPropostaAsync(Guid propostaId);
    Task<IEnumerable<Contratacao>> ListarContratacoesAsync();
    Task<Contratacao?> ObterContratacaoPorIdAsync(Guid id);
    Task<Contratacao?> ObterContratacaoPorPropostaIdAsync(Guid propostaId);
    Task<bool> DeletarContratacaoAsync(Guid id);
}

