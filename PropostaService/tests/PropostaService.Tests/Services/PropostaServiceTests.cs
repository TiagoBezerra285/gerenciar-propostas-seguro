using FluentAssertions;
using Moq;
using PropostaService.Application.Services;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Repositories;
using Xunit;

namespace PropostaService.Tests.Services;

public class PropostaServiceTests
{
    private readonly Mock<IPropostaRepository> _repositoryMock;
    private readonly PropostaServices _service;

    public PropostaServiceTests()
    {
        _repositoryMock = new Mock<IPropostaRepository>();
        _service = new PropostaServices(_repositoryMock.Object);
    }

    [Fact]
    public async Task CriarPropostaAsync_ComDadosValidos_DeveRetornarProposta()
    {
        // Arrange
        var nomeSegurado = "João Silva";
        var documentoSegurado = "12345678900";
        var valorPremio = 1000.00m;

        _repositoryMock
            .Setup(r => r.CriarAsync(It.IsAny<Proposta>()))
            .ReturnsAsync((Proposta p) => p);

        // Act
        var proposta = await _service.CriarPropostaAsync(nomeSegurado, documentoSegurado, valorPremio);

        // Assert
        proposta.Should().NotBeNull();
        proposta.NomeSegurado.Should().Be(nomeSegurado);
        proposta.DocumentoSegurado.Should().Be(documentoSegurado);
        proposta.ValorPremio.Should().Be(valorPremio);
        proposta.Status.Should().Be(StatusProposta.EmAnalise);
        _repositoryMock.Verify(r => r.CriarAsync(It.IsAny<Proposta>()), Times.Once);
    }

    [Fact]
    public async Task CriarPropostaAsync_ComNomeVazio_DeveLancarExcecao()
    {
        // Arrange
        var documentoSegurado = "12345678900";
        var valorPremio = 1000.00m;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarPropostaAsync("", documentoSegurado, valorPremio));
    }

    [Fact]
    public async Task CriarPropostaAsync_ComValorPremioZero_DeveLancarExcecao()
    {
        // Arrange
        var nomeSegurado = "João Silva";
        var documentoSegurado = "12345678900";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarPropostaAsync(nomeSegurado, documentoSegurado, 0));
    }

    [Fact]
    public async Task AlterarStatusPropostaAsync_ComPropostaExistente_DeveAlterarStatus()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new Proposta("João Silva", "12345678900", 1000.00m);
        
        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(propostaId))
            .ReturnsAsync(proposta);
        _repositoryMock
            .Setup(r => r.AtualizarAsync(It.IsAny<Proposta>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _service.AlterarStatusPropostaAsync(propostaId, StatusProposta.Aprovada);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Status.Should().Be(StatusProposta.Aprovada);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Proposta>()), Times.Once);
    }

    [Fact]
    public async Task AlterarStatusPropostaAsync_ComPropostaInexistente_DeveRetornarNull()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        
        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(propostaId))
            .ReturnsAsync((Proposta?)null);

        // Act
        var resultado = await _service.AlterarStatusPropostaAsync(propostaId, StatusProposta.Aprovada);

        // Assert
        resultado.Should().BeNull();
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Proposta>()), Times.Never);
    }
}

