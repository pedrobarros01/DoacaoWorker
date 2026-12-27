using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Interfaces
{
    public interface IBaseEntity
    {
        Guid Id { get; set; }
    }
}
