using ContratacaoService.Application.Ports;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Repositories;

namespace ContratacaoService.Application.Services;

public class ContratacaoServices : IContratacaoService
{
    private readonly IContratacaoRepository _repository;
    private readonly IPropostaServiceClient _propostaServiceClient;

    public ContratacaoServices(
        IContratacaoRepository repository,
        IPropostaServiceClient propostaServiceClient)
    {
        _repository = repository;
        _propostaServiceClient = propostaServiceClient;
    }

    public async Task<Contratacao> ContratarPropostaAsync(Guid propostaId)
    {
        // Verificar se já existe contratação para esta proposta
        var contratacaoExistente = await _repository.ObterPorPropostaIdAsync(propostaId);
        if (contratacaoExistente != null)
            throw new InvalidOperationException("Esta proposta já foi contratada.");

        // Verificar status da proposta no PropostaService
        var propostaStatus = await _propostaServiceClient.ObterStatusPropostaAsync(propostaId);
        if (propostaStatus == null)
            throw new InvalidOperationException("Proposta não encontrada.");

        // Status 2 = Aprovada
        if (propostaStatus.Status != 2)
            throw new InvalidOperationException("Apenas propostas aprovadas podem ser contratadas.");

        var contratacao = new Contratacao(propostaId);
        return await _repository.CriarAsync(contratacao);
    }

    public async Task<IEnumerable<Contratacao>> ListarContratacoesAsync()
    {
        return await _repository.ListarTodasAsync();
    }

    public async Task<Contratacao?> ObterContratacaoPorIdAsync(Guid id)
    {
        return await _repository.ObterPorIdAsync(id);
    }

    public async Task<Contratacao?> ObterContratacaoPorPropostaIdAsync(Guid propostaId)
    {
        return await _repository.ObterPorPropostaIdAsync(propostaId);
    }

    public async Task<bool> DeletarContratacaoAsync(Guid id)
    {
        return await _repository.DeletarAsync(id);
    }
}

