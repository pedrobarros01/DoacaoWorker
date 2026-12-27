using Doacao.Domain.Entities;
using Doacao.Infra.Data.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Doacao.Infra.Data;

public class SharedDbContext : DbContext
{
    public SharedDbContext(DbContextOptions<SharedDbContext> options)
        : base(options)
    {
        
    }
    public DbSet<Campanha> Campanha { get; set; }

    public DbSet<DoacaoProcessada> Doacao { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CampanhaMap());
        modelBuilder.ApplyConfiguration(new DoacaoProcessadaMap());
        base.OnModelCreating(modelBuilder);
    }
}
