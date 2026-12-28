using Doacao.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Data.Configuration;

public class DoacaoProcessadaMap : IEntityTypeConfiguration<DoacaoProcessada>
{
    public void Configure(EntityTypeBuilder<DoacaoProcessada> builder)
    {
        builder.ToTable("DoacaoProcessada");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ExternalId)
            .IsUnique();

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ProcessadoEm)
            .IsRequired();

        builder.Property(x => x.ValorDoacao)
            .IsRequired();

        builder.Property(x => x.CampanhaId)
            .IsRequired();

        builder.Property(x => x.IdUsuario)
            .IsRequired();

        builder.HasOne(x => x.Campanha)
            .WithMany(x => x.Doacoes)
            .HasForeignKey(x => x.CampanhaId);
    }
}
