namespace PropostaService.Domain.Entities;

public class Proposta
{
    public Guid Id { get; private set; }
    public string NomeSegurado { get; private set; }
    public string DocumentoSegurado { get; private set; }
    public decimal ValorPremio { get; private set; }
    public StatusProposta Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataAtualizacao { get; private set; }

    private Proposta() { } // EF Core

    public Proposta(string nomeSegurado, string documentoSegurado, decimal valorPremio)
    {
        Id = Guid.NewGuid();
        NomeSegurado = nomeSegurado;
        DocumentoSegurado = documentoSegurado;
        ValorPremio = valorPremio;
        Status = StatusProposta.EmAnalise;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarStatus(StatusProposta novoStatus)
    {
        if (Status == novoStatus)
            return;

        Status = novoStatus;
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool PodeSerContratada()
    {
        return Status == StatusProposta.Aprovada;
    }
}

