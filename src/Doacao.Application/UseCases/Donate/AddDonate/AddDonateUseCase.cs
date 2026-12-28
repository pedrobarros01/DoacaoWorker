using Doacao.Domain.Interfaces;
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
        public AddDonateUseCase(ICampaignDomainService campaignDomainService, IDonateDomainService donateDomainService)
        {
            _campaignDomainService = campaignDomainService;
            _donateDomainService = donateDomainService;
        }
        public Task<ProcessResponseWorker> Execute(DoacaoRecebidaEvent @event)
        {
            throw new NotImplementedException();
        }
    }
}
