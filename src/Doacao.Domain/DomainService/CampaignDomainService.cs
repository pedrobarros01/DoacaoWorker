using Doacao.Domain.Entities;
using Doacao.Domain.Interfaces;
using Doacao.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.DomainService
{
    public class CampaignDomainService : ICampaignDomainService
    {
        private readonly ICampaignRepository _campaignRepository;
        public CampaignDomainService(ICampaignRepository campaignRepository)
        {
            _campaignRepository = campaignRepository;
        }
        public Task<Campanha> GetCampaignActive(Guid externalId)
        {
            throw new NotImplementedException();
        }
    }
}
