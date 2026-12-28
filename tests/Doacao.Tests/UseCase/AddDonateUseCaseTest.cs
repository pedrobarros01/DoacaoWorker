using CommonTestUtilities.Database;
using CommonTestUtilities.Entities;
using Doacao.Application.UseCases.Donate.AddDonate;
using Doacao.Domain.DomainService;
using Doacao.Domain.Exception;
using Doacao.Infra.Persistence;
using Doacao.Infra.Repositories;
using Doacao.Tests.Fixture;
using Ong.Shared.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Tests.UseCase;

[Collection(nameof(CampanhaFixtureCollection))]
public class AddDonateUseCaseTest
{
    public CampanhaBuilder _campaignBuilder;
    public DoacaoBuilder _donateBuilder;
    public AddDonateUseCaseTest(CampanhaBuilder campanhaBuilder)
    {
        _campaignBuilder = campanhaBuilder;
        _donateBuilder = new DoacaoBuilder();
    }
    [Fact]
    public async Task AddDonateUseCase_Should_ProcessDonate()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var doacao = _donateBuilder.Build();
        var context = await ContextBuilder.GenerateContext(campanhas: [campanha]);
        var campanhaRepository = new CampaignRepository(context);
        var campanhaDomainService = new CampaignDomainService(campanhaRepository);
        var donateDomainService = new DonateDomainService();
        var unitOfWork = new UnitOfWork(context);
        var addDonateUseCase = new AddDonateUseCase(campanhaDomainService, donateDomainService, unitOfWork);

        // Act
        var result = await addDonateUseCase.Execute(new DoacaoRecebidaEvent
        {
            CampanhaId = campanha.ExternalId,
            ValorDoacao = doacao.ValorDoacao,
            IdUsuario = doacao.IdUsuario
        });


        //Assert
        Assert.Equal(campanha.ExternalId, result.Campaign.ExternalId);
        Assert.Equal(doacao.ValorDoacao, result.DonateValue);
        Assert.Equal(doacao.IdUsuario, result.UserId);
        Assert.Equal(campanha.ValorTotalArrecadado + doacao.ValorDoacao, result.DonateRaisesTotalValue);


    }
    [Fact]
    public async Task AddDonateUseCase_Should_ProcessDonate2()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var doacao = _donateBuilder.Build();
        campanha.Doacoes.Add(doacao);
        campanha.ValorTotalArrecadado += doacao.ValorDoacao;
        var doacao2 = _donateBuilder.Build();
        var context = await ContextBuilder.GenerateContext(campanhas: [campanha]);
        var campanhaRepository = new CampaignRepository(context);
        var campanhaDomainService = new CampaignDomainService(campanhaRepository);
        var donateDomainService = new DonateDomainService();
        var unitOfWork = new UnitOfWork(context);
        var addDonateUseCase = new AddDonateUseCase(campanhaDomainService, donateDomainService, unitOfWork);

        // Act
        var result = await addDonateUseCase.Execute(new DoacaoRecebidaEvent
        {
            CampanhaId = campanha.ExternalId,
            ValorDoacao = doacao2.ValorDoacao,
            IdUsuario = doacao2.IdUsuario
        });


        //Assert
        Assert.Equal(campanha.ExternalId, result.Campaign.ExternalId);
        Assert.Equal(doacao2.ValorDoacao, result.DonateValue);
        Assert.Equal(doacao2.IdUsuario, result.UserId);
        Assert.Equal(campanha.ValorTotalArrecadado + doacao2.ValorDoacao, result.DonateRaisesTotalValue);


    }
    [Fact]
    public async Task AddDonateUseCase_Should_ThrowBusinessExceptionWithCampaignNotFound()
    {
        // Arrange
        var campanha = _campaignBuilder.Build();
        var doacao = _donateBuilder.Build();
        campanha.Doacoes.Add(doacao);
        campanha.ValorTotalArrecadado += doacao.ValorDoacao;
        var doacao2 = _donateBuilder.Build();
        var context = await ContextBuilder.GenerateContext(campanhas: [campanha]);
        var campanhaRepository = new CampaignRepository(context);
        var campanhaDomainService = new CampaignDomainService(campanhaRepository);
        var donateDomainService = new DonateDomainService();
        var unitOfWork = new UnitOfWork(context);
        var addDonateUseCase = new AddDonateUseCase(campanhaDomainService, donateDomainService, unitOfWork);

        // Act
        await Assert.ThrowsAsync<BusinessException>(() => addDonateUseCase.Execute(new DoacaoRecebidaEvent
        {
            CampanhaId = Guid.NewGuid(),
            ValorDoacao = doacao2.ValorDoacao,
            IdUsuario = doacao2.IdUsuario
        }));


    }
    [Fact]
    public async Task AddDonateUseCase_Should_ThrowBusinessExceptionWithCampaignIsNotActive()
    {
        // Arrange
        var campanha = _campaignBuilder.Build(Domain.Enum.CampanhaStatus.Concluida);
        var doacao = _donateBuilder.Build();
        campanha.Doacoes.Add(doacao);
        campanha.ValorTotalArrecadado += doacao.ValorDoacao;
        var doacao2 = _donateBuilder.Build();
        var context = await ContextBuilder.GenerateContext(campanhas: [campanha]);
        var campanhaRepository = new CampaignRepository(context);
        var unitOfWork = new UnitOfWork(context); 
        var campanhaDomainService = new CampaignDomainService(campanhaRepository);
        var donateDomainService = new DonateDomainService();
        var addDonateUseCase = new AddDonateUseCase(campanhaDomainService, donateDomainService, unitOfWork);

        // Act
        await Assert.ThrowsAsync<BusinessException>(() => addDonateUseCase.Execute(new DoacaoRecebidaEvent
        {
            CampanhaId = campanha.ExternalId,
            ValorDoacao = doacao2.ValorDoacao,
            IdUsuario = doacao2.IdUsuario
        }));


    }
    [Fact]
    public async Task AddDonateUseCase_Should_ThrowBusinessExceptionWithDonateValueIsInvalid()
    {
        // Arrange
        var campanha = _campaignBuilder.Build(Domain.Enum.CampanhaStatus.Concluida);
        var doacao = _donateBuilder.Build();
        campanha.Doacoes.Add(doacao);
        campanha.ValorTotalArrecadado += doacao.ValorDoacao;
        var doacao2 = _donateBuilder.Build();
        var context = await ContextBuilder.GenerateContext(campanhas: [campanha]);
        var campanhaRepository = new CampaignRepository(context);
        var campanhaDomainService = new CampaignDomainService(campanhaRepository);
        var donateDomainService = new DonateDomainService();
        var unitOfWork = new UnitOfWork(context);
        var addDonateUseCase = new AddDonateUseCase(campanhaDomainService, donateDomainService, unitOfWork);

        // Act
        await Assert.ThrowsAsync<BusinessException>(() => addDonateUseCase.Execute(new DoacaoRecebidaEvent
        {
            CampanhaId = campanha.ExternalId,
            ValorDoacao = 0,
            IdUsuario = doacao2.IdUsuario
        }));


    }
}
