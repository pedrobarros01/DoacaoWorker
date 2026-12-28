using Doacao.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Interfaces;

public interface IDonateDomainService
{
    Task<DoacaoProcessada> CreateDonate(decimal ValorDoacao, Guid IdUsuario);

}
