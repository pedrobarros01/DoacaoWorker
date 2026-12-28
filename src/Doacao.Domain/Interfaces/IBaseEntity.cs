using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Interfaces
{
    public interface IBaseEntity
    {
        long Id { get; set; }
        Guid ExternalId { get; set; }

    }
}
