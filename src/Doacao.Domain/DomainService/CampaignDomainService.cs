using Doacao.Domain.Entities;
using Doacao.Domain.Exception;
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
        public async Task<Campanha> GetCampaignActive(Guid externalId)
        {
            var campaign = await _campaignRepository.GetByExternalId(externalId);
            if(campaign.Status != Enum.CampanhaStatus.Ativa)
            {
                throw new BusinessException("Campanha não está ativa, logo não pode ser efetuado o processo de doação.");
            }
            return campaign;
        }

        public Task<Campanha> UpdateCampaign(Campanha campaign)
        {
            var updatedCampaign = _campaignRepository.Update(campaign);
            return Task.FromResult(updatedCampaign);
        }
    }
}
