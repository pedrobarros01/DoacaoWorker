using CommonTestUtilities.Database;
using CommonTestUtilities.Entities;
using Doacao.Domain.Exception;
using Doacao.Infra.Repositories;
using Doacao.Tests.Fixture;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Tests.Repository;

[Collection(nameof(CampanhaFixtureCollection))]
public class CampaignRepositoryTest
{
    public CampanhaBuilder _campaignBuilder;
    public CampaignRepositoryTest(CampanhaBuilder campaignBuilder)
    {
        _campaignBuilder = campaignBuilder;
    }

    [Fact]
    public async Task GetByExternalId_ShouldReturnCampanha_WhenValidExternalIdIsProvided()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var context = await ContextBuilder.GenerateContext(null, [campanha]);
        var repository = new CampaignRepository(context);
        var externalId = campanha.ExternalId;

        // Act
        var result = await repository.GetByExternalId(externalId);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(campanha.ExternalId, result.ExternalId);
    }

    [Fact]
    public async Task GetByExternalId_ThrowBusinbessException_WhenInvalidExternalIdIsProvided()
    {
        // Arrange
        var invalidExternalId = Guid.NewGuid();
        var context = await ContextBuilder.GenerateContext();
        var repository = new CampaignRepository(context);
        // Act & Assert
        await Assert.ThrowsAsync<BusinessException>(async () => await repository.GetByExternalId(invalidExternalId));
    }
}
