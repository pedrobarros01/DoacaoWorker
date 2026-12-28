using CommonTestUtilities.Database;
using CommonTestUtilities.Entities;
using Doacao.Domain.DomainService;
using Doacao.Domain.Exception;
using Doacao.Infra.Repositories;
using Doacao.Tests.Fixture;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Tests.DomainService;

[Collection(nameof(DonateFixtureCollection))]
public class DonateDomainServiceTest
{
    public DoacaoBuilder _donateBuilder;
    public DonateDomainServiceTest(DoacaoBuilder donateBuilder)
    {
        _donateBuilder = donateBuilder;
    }

    [Fact]
    public async Task DonateDomainService_ShouldReturnProcessedDonation()
    {
        var domainService = new DonateDomainService();
        var donate = _donateBuilder.Build();
        var doacaoProcessada = await domainService.CreateDonate(donate.ValorDoacao, donate.IdUsuario);

        Assert.NotNull(doacaoProcessada);
        Assert.Equal(donate.ValorDoacao, doacaoProcessada.ValorDoacao);

    }

    
}
