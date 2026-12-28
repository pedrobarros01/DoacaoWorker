using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task Commit();
    }
}
