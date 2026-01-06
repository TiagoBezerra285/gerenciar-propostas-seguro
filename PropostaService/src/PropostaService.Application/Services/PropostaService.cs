using PropostaService.Domain.Entities;
using PropostaService.Domain.Repositories;

namespace PropostaService.Application.Services;

public class PropostaServices : IPropostaService
{
    private readonly IPropostaRepository _repository;

    public PropostaServices(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Proposta> CriarPropostaAsync(string nomeSegurado, string documentoSegurado, decimal valorPremio)
    {
        if (string.IsNullOrWhiteSpace(nomeSegurado))
            throw new ArgumentException("Nome do segurado não pode ser vazio", nameof(nomeSegurado));

        if (string.IsNullOrWhiteSpace(documentoSegurado))
            throw new ArgumentException("Documento do segurado não pode ser vazio", nameof(documentoSegurado));

        if (valorPremio <= 0)
            throw new ArgumentException("Valor do prêmio deve ser maior que zero", nameof(valorPremio));

        var proposta = new Proposta(nomeSegurado, documentoSegurado, valorPremio);
        return await _repository.CriarAsync(proposta);
    }

    public async Task<IEnumerable<Proposta>> ListarPropostasAsync()
    {
        return await _repository.ListarTodasAsync();
    }

    public async Task<Proposta?> ObterPropostaPorIdAsync(Guid id)
    {
        return await _repository.ObterPorIdAsync(id);
    }

    public async Task<Proposta?> AlterarStatusPropostaAsync(Guid id, StatusProposta novoStatus)
    {
        var proposta = await _repository.ObterPorIdAsync(id);
        if (proposta == null)
            return null;

        proposta.AlterarStatus(novoStatus);
        await _repository.AtualizarAsync(proposta);
        return proposta;
    }

    public async Task<bool> DeletarPropostaAsync(Guid id)
    {
        return await _repository.DeletarAsync(id);
    }
}

