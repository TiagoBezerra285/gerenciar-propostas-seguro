using Microsoft.EntityFrameworkCore;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Repositories;
using ContratacaoService.Infrastructure.Data;

namespace ContratacaoService.Infrastructure.Repositories;

public class ContratacaoRepository : IContratacaoRepository
{
    private readonly ContratacaoDbContext _context;

    public ContratacaoRepository(ContratacaoDbContext context)
    {
        _context = context;
    }

    public async Task<Contratacao?> ObterPorIdAsync(Guid id)
    {
        return await _context.Contratacoes.FindAsync(id);
    }

    public async Task<Contratacao?> ObterPorPropostaIdAsync(Guid propostaId)
    {
        return await _context.Contratacoes
            .FirstOrDefaultAsync(c => c.PropostaId == propostaId);
    }

    public async Task<IEnumerable<Contratacao>> ListarTodasAsync()
    {
        return await _context.Contratacoes.ToListAsync();
    }

    public async Task<Contratacao> CriarAsync(Contratacao contratacao)
    {
        await _context.Contratacoes.AddAsync(contratacao);
        await _context.SaveChangesAsync();
        return contratacao;
    }

    public async Task<bool> DeletarAsync(Guid id)
    {
        var contratacao = await _context.Contratacoes.FindAsync(id);
        if (contratacao == null)
            return false;

        _context.Contratacoes.Remove(contratacao);
        await _context.SaveChangesAsync();
        return true;
    }
}

