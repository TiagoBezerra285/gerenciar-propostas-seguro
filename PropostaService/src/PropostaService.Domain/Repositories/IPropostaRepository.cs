namespace PropostaService.Domain.Repositories;

public interface IPropostaRepository
{
    Task<Entities.Proposta?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Entities.Proposta>> ListarTodasAsync();
    Task<Entities.Proposta> CriarAsync(Entities.Proposta proposta);
    Task AtualizarAsync(Entities.Proposta proposta);
    Task<bool> DeletarAsync(Guid id);
}

