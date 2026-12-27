using Doacao.Domain.Entities;
using Doacao.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doacao.Infra.Data.Configuration;

public class CampanhaMap : IEntityTypeConfiguration<Campanha>
{
    public void Configure(EntityTypeBuilder<Campanha> builder)
    {
        builder.ToTable("Campanha");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.HasIndex(x => x.ExternalId)
            .IsUnique();

        builder.Property(x => x.Titulo)
            .IsRequired();

        builder.Property(x => x.Descricao)
            .IsRequired();

        builder.Property(x => x.DataInicio)
            .IsRequired();

        builder.Property(x => x.DataFim)
            .IsRequired();

        builder.Property(x => x.MetaFinanceira)
            .IsRequired();

        builder.Property(x => x.ExternalId)
            .IsRequired();

        builder.HasMany(x => x.Doacoes)
            .WithOne(x => x.Campanha)
            .HasForeignKey(x => x.CampanhaId);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion(
                status => status.ToString(),
                value => Enum.Parse<CampanhaStatus>(value)
            )
            .HasMaxLength(30);
    }
}
