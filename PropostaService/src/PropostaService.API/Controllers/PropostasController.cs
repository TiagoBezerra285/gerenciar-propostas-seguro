using Microsoft.AspNetCore.Mvc;
using PropostaService.Application.Services;
using PropostaService.Domain.Entities;

namespace PropostaService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropostasController : ControllerBase
{
    private readonly IPropostaService _propostaService;

    public PropostasController(IPropostaService propostaService)
    {
        _propostaService = propostaService;
    }

    [HttpPost]
    public async Task<ActionResult<Proposta>> CriarProposta([FromBody] CriarPropostaRequest request)
    {
        try
        {
            var proposta = await _propostaService.CriarPropostaAsync(
                request.NomeSegurado,
                request.DocumentoSegurado,
                request.ValorPremio);

            return CreatedAtAction(nameof(ObterProposta), new { id = proposta.Id }, proposta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Proposta>>> ListarPropostas()
    {
        var propostas = await _propostaService.ListarPropostasAsync();
        return Ok(propostas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Proposta>> ObterProposta(Guid id)
    {
        var proposta = await _propostaService.ObterPropostaPorIdAsync(id);
        if (proposta == null)
            return NotFound();

        return Ok(new
        {
            proposta.Id,
            proposta.NomeSegurado,
            proposta.DocumentoSegurado,
            proposta.ValorPremio,
            Status = (int)proposta.Status,
            proposta.DataCriacao,
            proposta.DataAtualizacao
        });
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<Proposta>> AlterarStatus(Guid id, [FromBody] AlterarStatusRequest request)
    {
        if (!Enum.IsDefined(typeof(StatusProposta), request.Status))
            return BadRequest("Status inválido. Valores aceitos: 1 (EmAnálise), 2 (Aprovada), 3 (Rejeitada)");

        var statusEnum = (StatusProposta)request.Status;
        var proposta = await _propostaService.AlterarStatusPropostaAsync(id, statusEnum);
        if (proposta == null)
            return NotFound();

        return Ok(proposta);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarProposta(Guid id)
    {
        var deletado = await _propostaService.DeletarPropostaAsync(id);
        if (!deletado)
            return NotFound();

        return NoContent();
    }
}

public record CriarPropostaRequest(string NomeSegurado, string DocumentoSegurado, decimal ValorPremio);
public record AlterarStatusRequest(int Status);

