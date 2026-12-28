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

[Collection(nameof(CampanhaFixtureCollection))]
public class CampaignDomainServiceTest
{
    public CampanhaBuilder _campaignBuilder;
    public CampaignDomainServiceTest(CampanhaBuilder campanhaBuilder)
    {
        _campaignBuilder = campanhaBuilder;
    }

    [Fact]
    public async Task CampaignDomainService_ShouldReturnCampaignActive()
    {
        var campanha = _campaignBuilder.Build();
        var context = await ContextBuilder.GenerateContext(null, [campanha]);
        var repository = new CampaignRepository(context);
        var domainService = new CampaignDomainService(repository);
        var externalId = campanha.ExternalId;
        
        var result = await domainService.GetCampaignActive(externalId);

        Assert.NotNull(result);
        Assert.Equal(campanha.ExternalId, result.ExternalId);
    }

    [Fact]
    public async Task CampaignDomainService_ShouldThrowBusinessException_WhenCampaignIsNotActive()
    {
        var campanha = _campaignBuilder.Build(Domain.Enum.CampanhaStatus.Cancelada);
        var context = await ContextBuilder.GenerateContext(null, [campanha]);
        var repository = new CampaignRepository(context);
        var domainService = new CampaignDomainService(repository);
        var externalId = campanha.ExternalId;

        await Assert.ThrowsAsync<BusinessException>(() => domainService.GetCampaignActive(externalId));
    }

    [Fact]
    public async Task CampaignDomainService_ShouldThrowBusinessException_WhenCampaignIsNotFound()
    {
        var campanha = _campaignBuilder.Build(Domain.Enum.CampanhaStatus.Ativa);
        var context = await ContextBuilder.GenerateContext(null, [campanha]);
        var repository = new CampaignRepository(context);
        var domainService = new CampaignDomainService(repository);
        var externalId = campanha.ExternalId;

        await Assert.ThrowsAsync<BusinessException>(() => domainService.GetCampaignActive(Guid.NewGuid()));
    }
    [Fact]
    public async Task CampaignDomainService_ShouldUpdateCampaign()
    {
        var campanha = _campaignBuilder.Build(Domain.Enum.CampanhaStatus.Ativa);
        var context = await ContextBuilder.GenerateContext(null, [campanha]);
        var repository = new CampaignRepository(context);
        var domainService = new CampaignDomainService(repository);
        campanha.Status = Domain.Enum.CampanhaStatus.Cancelada;
        var updatedCampaign = await domainService.UpdateCampaign(campanha);
        Assert.NotNull(updatedCampaign);
        Assert.Equal(Domain.Enum.CampanhaStatus.Cancelada, updatedCampaign.Status);
    }
}
