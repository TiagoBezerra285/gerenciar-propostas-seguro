namespace ContratacaoService.Application.Ports;

public interface IPropostaServiceClient
{
    Task<PropostaStatusDto?> ObterStatusPropostaAsync(Guid propostaId);
}

public record PropostaStatusDto(Guid Id, int Status);

