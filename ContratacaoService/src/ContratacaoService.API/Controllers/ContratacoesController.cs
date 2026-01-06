using Microsoft.AspNetCore.Mvc;
using ContratacaoService.Application.Services;

namespace ContratacaoService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratacoesController : ControllerBase
{
    private readonly IContratacaoService _contratacaoService;

    public ContratacoesController(IContratacaoService contratacaoService)
    {
        _contratacaoService = contratacaoService;
    }

    [HttpPost]
    public async Task<ActionResult<Domain.Entities.Contratacao>> ContratarProposta([FromBody] ContratarPropostaRequest request)
    {
        try
        {
            var contratacao = await _contratacaoService.ContratarPropostaAsync(request.PropostaId);
            return CreatedAtAction(nameof(ObterContratacao), new { id = contratacao.Id }, contratacao);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Domain.Entities.Contratacao>>> ListarContratacoes()
    {
        var contratacoes = await _contratacaoService.ListarContratacoesAsync();
        return Ok(contratacoes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Domain.Entities.Contratacao>> ObterContratacao(Guid id)
    {
        var contratacao = await _contratacaoService.ObterContratacaoPorIdAsync(id);
        if (contratacao == null)
            return NotFound();

        return Ok(contratacao);
    }

    [HttpGet("proposta/{propostaId}")]
    public async Task<ActionResult<Domain.Entities.Contratacao>> ObterContratacaoPorProposta(Guid propostaId)
    {
        var contratacao = await _contratacaoService.ObterContratacaoPorPropostaIdAsync(propostaId);
        if (contratacao == null)
            return NotFound();

        return Ok(contratacao);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarContratacao(Guid id)
    {
        var deletado = await _contratacaoService.DeletarContratacaoAsync(id);
        if (!deletado)
            return NotFound();

        return NoContent();
    }
}

public record ContratarPropostaRequest(Guid PropostaId);

