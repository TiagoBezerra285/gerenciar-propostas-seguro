using ContratacaoService.Domain.Entities;
using ContratacaoService.Infrastructure.Data;

namespace ContratacaoService.Infrastructure.Data;

public static class ContratacaoDbSeeder
{
    public static void Seed(ContratacaoDbContext context)
    {
        // Verifica se já existem dados
        if (context.Contratacoes.Any())
            return;

        // Nota: Para criar contratações de exemplo, você precisaria ter propostas aprovadas
        // Isso geralmente é feito manualmente através da API ou em um ambiente de desenvolvimento
        // Por isso, vamos deixar essa tabela vazia inicialmente
    }
}

