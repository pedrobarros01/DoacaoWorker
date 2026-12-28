using Doacao.Domain.Entities;
using Doacao.Infra.Data.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Doacao.Infra.Data;

public class WorkerDbContext : DbContext
{
    public WorkerDbContext(DbContextOptions<WorkerDbContext> options)
        : base(options)
    {
    }
    public DbSet<Log> Log { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new LogMap());
        
        base.OnModelCreating(modelBuilder);
    }
}
