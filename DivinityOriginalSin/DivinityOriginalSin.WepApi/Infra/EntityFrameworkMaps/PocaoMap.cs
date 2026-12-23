using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class PocaoMap : IEntityTypeConfiguration<Pocao>
    {
        public void Configure(EntityTypeBuilder<Pocao> builder)
        {
            builder.Property(b => b.Id);

            builder.Property(b => b.Titulo).IsRequired().HasColumnType("varchar(200)");
            builder.Property(b => b.Descricao).IsRequired().HasColumnType("varchar(500)");
            builder.Property(b => b.CriadoEm).IsRequired().HasColumnType("datetime");
            builder.Property(b => b.Tipo).HasConversion(new EnumToStringConverter<ETipoPocao>()).IsRequired();

            builder.Property(b => b.Peso).HasPrecision(18, 2).IsRequired();

            builder.Property(b => b.Excluido).HasColumnType("bit").HasDefaultValue(false);


            builder.HasOne(i => i.Imagem)
               .WithMany()
               .HasForeignKey(i => i.ImagemId)
               .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
