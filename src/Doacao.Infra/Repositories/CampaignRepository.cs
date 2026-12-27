using Doacao.Domain.Entities;
using Doacao.Domain.Enum;
using Doacao.Domain.Exception;
using Doacao.Domain.Interfaces.Repositories;
using Doacao.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Repositories;

public class CampaignRepository(SharedDbContext context) : BaseRepository<Campanha>(context), ICampaignRepository
{
    public async Task<Campanha> GetByExternalId(Guid externalId)
    {
        var campaign = await BaseQuery(true).FirstOrDefaultAsync(c => c.ExternalId == externalId);
        if(campaign == null)
          throw new BusinessException("Campanha não encontrada");
        return campaign;
    }
}
