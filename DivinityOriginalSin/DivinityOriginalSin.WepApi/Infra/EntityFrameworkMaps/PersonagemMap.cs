using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class PersonagemMap : IEntityTypeConfiguration<Personagem>
    {
        public void Configure(EntityTypeBuilder<Personagem> builder)
        {
            builder.Property(b => b.Id);

            builder.Property(b => b.Nome).IsRequired().HasColumnType("varchar(200)");

            builder.Property(b => b.Descricao).IsRequired().HasColumnType("varchar(500)");

            builder.Property(b => b.Valor).HasColumnType("int").IsRequired();

            builder.Property(b => b.Valor).HasColumnType("int").IsRequired();

            builder.Property(b => b.Atitude).HasColumnType("int").IsRequired();

            builder.Property(b => b.Nivel).HasColumnType("int").IsRequired();

            builder.Property(b => b.CriadoEm).IsRequired().HasColumnType("datetime2");

            builder.Property(b => b.Excluido).HasColumnType("bit").HasDefaultValue(false);

            builder.Property(b => b.NivelPrivilegio).HasConversion(new EnumToStringConverter<ENivelPrivilegio>()).IsRequired();


            builder.HasOne(i => i.Imagem)
               .WithOne()
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(i => i.Inventario)
                .WithOne()
                .HasForeignKey<Inventario>(i => i.PersonagemId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
