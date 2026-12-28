using Doacao.Domain.Interfaces;
using Doacao.Domain.Interfaces.Repositories;
using Doacao.Domain.Views;
using Ong.Shared.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Application.UseCases.Donate.AddDonate
{
    public class AddDonateUseCase : IAddDonateUseCase
    {
        private readonly ICampaignDomainService _campaignDomainService;
        private readonly IDonateDomainService _donateDomainService;
        private readonly IUnitOfWork _unitOfWork;
        public AddDonateUseCase(ICampaignDomainService campaignDomainService, IDonateDomainService donateDomainService, IUnitOfWork unitOfWork)
        {
            _campaignDomainService = campaignDomainService;
            _donateDomainService = donateDomainService;
            _unitOfWork = unitOfWork;
        }
        public async Task<ProcessResponseWorker> Execute(DoacaoRecebidaEvent @event)
        {
            var campaign = await _campaignDomainService.GetCampaignActive(@event.CampanhaId);
            var donate = await _donateDomainService.CreateDonate(@event.ValorDoacao, @event.IdUsuario);
            campaign.AddDonate(donate);
            campaign.UpdateValorTotalArrecadado(donate.ValorDoacao);
            campaign = await _campaignDomainService.UpdateCampaign(campaign);
            await _unitOfWork.Commit();
            return new ProcessResponseWorker(campaign, donate.ExternalId, donate.ValorDoacao, campaign.ValorTotalArrecadado, donate.IdUsuario);

        }
    }
}
