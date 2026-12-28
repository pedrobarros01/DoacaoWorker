using CommonTestUtilities.Entities;
using Doacao.Domain.Entities;
using Doacao.Domain.Exception;
using Doacao.Tests.Fixture;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Tests.Entities;

[Collection(nameof(DonateFixtureCollection))]
public class DoacaoProcessadaTest
{
    public DoacaoBuilder _donateBuilder;
    public DoacaoProcessadaTest(DoacaoBuilder donateBuilder)
    {
        _donateBuilder = donateBuilder;
    }

    [Fact]
    public void Build_ShouldCreateDoacaoProcessadaWithValidProperties()
    {
        // Act
        var doacao = _donateBuilder.Build();
        var doacaoProcessada = new DoacaoProcessada(doacao.ValorDoacao, doacao.IdUsuario);
        // Assert
        Assert.NotNull(doacao);
        Assert.True(doacao.Id > 0);
        Assert.NotEqual(Guid.Empty, doacao.ExternalId);
        Assert.NotEqual(Guid.Empty, doacao.IdUsuario);
        Assert.True(doacao.ProcessadoEm <= DateTime.Now);
        Assert.InRange(doacao.ValorDoacao, 10.50m, 500.75m);
    }

    [Fact]
    public void Build_ShouldThrowBusinessException_WhenValorDoacaoIsInvalid()
    {
        // Arrange
        decimal valorDoacao = 0m;
        // Act & Assert
        Assert.Throws<BusinessException>(() =>
        {
            var doacao = _donateBuilder.Build(valorDoacao);
            var doacaoProcessada = new DoacaoProcessada(doacao.ValorDoacao, doacao.IdUsuario);
        });
    }
}
