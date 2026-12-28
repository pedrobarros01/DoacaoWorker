using Doacao.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Interfaces.Repositories;

public interface ICampaignRepository : IBaseRepository<Campanha>
{
    Task<Campanha> GetByExternalId(Guid externalId);
}
