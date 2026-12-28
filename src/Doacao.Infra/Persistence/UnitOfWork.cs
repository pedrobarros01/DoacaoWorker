using Doacao.Domain.Enum;
using Doacao.Domain.Interfaces.Repositories;
using Doacao.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Persistence
{
    public class UnitOfWork(SharedDbContext context) : IUnitOfWork, IDisposable
    {
        private readonly SharedDbContext _context = context;
        public async Task Commit()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
