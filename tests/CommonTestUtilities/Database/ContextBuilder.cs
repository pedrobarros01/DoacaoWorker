using Doacao.Domain.Entities;
using Doacao.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommonTestUtilities.Database
{
    public static class ContextBuilder
    {
        public static async Task<SharedDbContext> GenerateContext(List<DoacaoProcessada> doacoes = null, List<Campanha> campanhas = null)
        {
            var options = new DbContextOptionsBuilder<SharedDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new SharedDbContext(options);
            if (campanhas != null)
                context.Campanha.AddRange(campanhas);
            if (doacoes != null)
                context.Doacao.AddRange(doacoes);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();
            return context;
        }
    }
}
