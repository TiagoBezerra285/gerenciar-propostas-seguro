using PropostaService.Domain.Entities;
using PropostaService.Infrastructure.Data;

namespace PropostaService.Infrastructure.Data;

public static class PropostaDbSeeder
{
    public static void Seed(PropostaDbContext context)
    {
        // Verifica se já existem dados
        if (context.Propostas.Any())
            return;

        var propostas = new List<Proposta>
        {
            new Proposta("João Silva", "12345678900", 1500.00m),
            new Proposta("Maria Santos", "98765432100", 2000.00m),
            new Proposta("Pedro Oliveira", "11122233344", 1800.00m)
        };

        // Aprova uma proposta para exemplo
        propostas[0].AlterarStatus(StatusProposta.Aprovada);
        propostas[1].AlterarStatus(StatusProposta.EmAnalise);

        context.Propostas.AddRange(propostas);
        context.SaveChanges();
    }
}

