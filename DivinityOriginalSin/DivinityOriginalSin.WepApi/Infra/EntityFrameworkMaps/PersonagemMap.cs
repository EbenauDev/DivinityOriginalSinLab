using System;
using DivinityOriginalSin.WepApi.Dominio.Personagem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps;

public class PersonagemMap : IEntityTypeConfiguration<Personagem>
{
    public void Configure(EntityTypeBuilder<Personagem> builder)
    {
        builder.ToTable("Personagem");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome).IsRequired().HasColumnType("varchar(100)");

        builder.Property(p => p.Nivel).IsRequired();

        builder.Property(p => p.Atitude).IsRequired();

        builder.Property(p => p.Gold).IsRequired();

        builder.HasOne(p => p.Atributos)
            .WithOne()
            .HasForeignKey<AtributosPersonagem>(a => a.PersonagemId)
            .IsRequired();

        builder.HasOne(p => p.Foto)
            .WithOne()
            .HasForeignKey<FotoPersonagem>(f => f.PersonagemId);



    }
}
