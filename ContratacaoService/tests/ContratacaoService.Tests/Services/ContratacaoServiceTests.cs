using FluentAssertions;
using Moq;
using ContratacaoService.Application.Ports;
using ContratacaoService.Application.Services;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Repositories;
using Xunit;

namespace ContratacaoService.Tests.Services;

public class ContratacaoServiceTests
{
    private readonly Mock<IContratacaoRepository> _repositoryMock;
    private readonly Mock<IPropostaServiceClient> _propostaServiceClientMock;
    private readonly ContratacaoServices _service;

    public ContratacaoServiceTests()
    {
        _repositoryMock = new Mock<IContratacaoRepository>();
        _propostaServiceClientMock = new Mock<IPropostaServiceClient>();
        _service = new ContratacaoServices(_repositoryMock.Object, _propostaServiceClientMock.Object);
    }

    [Fact]
    public async Task ContratarPropostaAsync_ComPropostaAprovada_DeveCriarContratacao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        
        _repositoryMock
            .Setup(r => r.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync((Contratacao?)null);
        
        _propostaServiceClientMock
            .Setup(c => c.ObterStatusPropostaAsync(propostaId))
            .ReturnsAsync(new PropostaStatusDto(propostaId, 2)); // 2 = Aprovada
        
        _repositoryMock
            .Setup(r => r.CriarAsync(It.IsAny<Contratacao>()))
            .ReturnsAsync((Contratacao c) => c);

        // Act
        var contratacao = await _service.ContratarPropostaAsync(propostaId);

        // Assert
        contratacao.Should().NotBeNull();
        contratacao.PropostaId.Should().Be(propostaId);
        _repositoryMock.Verify(r => r.CriarAsync(It.IsAny<Contratacao>()), Times.Once);
    }

    [Fact]
    public async Task ContratarPropostaAsync_ComPropostaNaoAprovada_DeveLancarExcecao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        
        _repositoryMock
            .Setup(r => r.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync((Contratacao?)null);
        
        _propostaServiceClientMock
            .Setup(c => c.ObterStatusPropostaAsync(propostaId))
            .ReturnsAsync(new PropostaStatusDto(propostaId, 1)); // 1 = EmAnalise

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.ContratarPropostaAsync(propostaId));
    }

    [Fact]
    public async Task ContratarPropostaAsync_ComContratacaoJaExistente_DeveLancarExcecao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var contratacaoExistente = new Contratacao(propostaId);
        
        _repositoryMock
            .Setup(r => r.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync(contratacaoExistente);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.ContratarPropostaAsync(propostaId));
        
        _propostaServiceClientMock.Verify(c => c.ObterStatusPropostaAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task ContratarPropostaAsync_ComPropostaNaoEncontrada_DeveLancarExcecao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        
        _repositoryMock
            .Setup(r => r.ObterPorPropostaIdAsync(propostaId))
            .ReturnsAsync((Contratacao?)null);
        
        _propostaServiceClientMock
            .Setup(c => c.ObterStatusPropostaAsync(propostaId))
            .ReturnsAsync((PropostaStatusDto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.ContratarPropostaAsync(propostaId));
    }
}

