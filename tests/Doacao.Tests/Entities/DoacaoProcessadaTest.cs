using CommonTestUtilities.Entities;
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
        doacao.Create();
        // Assert
        Assert.NotNull(doacao);
        Assert.True(doacao.Id > 0);
        Assert.NotEqual(Guid.Empty, doacao.ExternalId);
        Assert.NotEqual(Guid.Empty, doacao.IdUsuario);
        Assert.True(doacao.ProcessadoEm <= DateTime.Now);
        Assert.InRange(doacao.ValorDoacao, 10.50m, 500.75m);
    }
}
