namespace ContratacaoService.Domain.Repositories;

public interface IContratacaoRepository
{
    Task<Entities.Contratacao?> ObterPorIdAsync(Guid id);
    Task<Entities.Contratacao?> ObterPorPropostaIdAsync(Guid propostaId);
    Task<IEnumerable<Entities.Contratacao>> ListarTodasAsync();
    Task<Entities.Contratacao> CriarAsync(Entities.Contratacao contratacao);
    Task<bool> DeletarAsync(Guid id);
}

