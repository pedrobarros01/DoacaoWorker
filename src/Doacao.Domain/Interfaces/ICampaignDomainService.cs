using Doacao.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Interfaces
{
    public interface ICampaignDomainService
    {
        Task<Campanha> GetCampaignActive(Guid externalId);
        Task<Campanha> UpdateCampaign(Campanha campaign);
    }
}
