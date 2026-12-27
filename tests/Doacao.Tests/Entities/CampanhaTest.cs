using CommonTestUtilities.Entities;
using Doacao.Tests.Fixture;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Tests.Entities;

[Collection(nameof(CampanhaFixtureCollection))]
public class CampanhaTest
{
    public CampanhaBuilder _campaignBuilder;
    public CampanhaTest(CampanhaBuilder campaignBuilder)
    {
        _campaignBuilder = campaignBuilder;
    }
    [Fact]
    public void UpdateValorTotalArrecadado_ShouldUpdateValorTotalArrecadado_WhenValidValueIsProvided()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var novoValor = 1000m;
        decimal result = campanha.ValorTotalArrecadado + novoValor;

        // Act
        campanha.UpdateValorTotalArrecadado(novoValor);
        // Assert
        Assert.Equal(result, campanha.ValorTotalArrecadado);
    }

    [Fact]
    public void UpdateValorTotalArrecadado_ShouldThrowArgumentException_WhenNegativeValueIsProvided()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var novoValorNegativo = -100m;
        // Act & Assert
        Assert.Throws<ArgumentException>(() => campanha.UpdateValorTotalArrecadado(novoValorNegativo));
    }

    [Fact]
    public void UpdateValorTotalArrecadado_ShouldThrowArgumentException_WhenZeroValueIsProvided()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var zeroValue = 0m;
        // Act & Assert
        Assert.Throws<ArgumentException>(() => campanha.UpdateValorTotalArrecadado(zeroValue));
    }
}
