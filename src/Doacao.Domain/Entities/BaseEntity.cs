using Doacao.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Entities
{
    public class BaseEntity : IBaseEntity
    {
        public long Id { get; set; }
        public Guid ExternalId { get; set; }
        public void CreateBaseEntity()
        {
            ExternalId = Guid.NewGuid();
        }

    }
}
