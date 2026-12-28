using Doacao.Domain.Entities;
using Doacao.Domain.Exception;
using Doacao.Domain.Interfaces;
using Doacao.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.DomainService
{
    public class DonateDomainService : IDonateDomainService
    {
        
        public async Task<DoacaoProcessada> CreateDonate(decimal ValorDoacao, Guid IdUsuario)
        {
            var donate = new DoacaoProcessada(ValorDoacao, IdUsuario);
            return donate;
        }
        
    }
}
