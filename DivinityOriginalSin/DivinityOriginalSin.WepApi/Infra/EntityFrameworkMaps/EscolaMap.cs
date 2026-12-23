using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class EscolaMap : IEntityTypeConfiguration<Escola>
    {
        public void Configure(EntityTypeBuilder<Escola> builder)
        {
            builder.Property(b => b.Id);

            builder.Property(b => b.Titulo).IsRequired().HasColumnType("varchar(200)");

            builder.Property(b => b.Descricao).IsRequired().HasColumnType("varchar(500)");

            builder.Property(b => b.CriadoEm).IsRequired().HasColumnType("datetime2");

            builder.Property(b => b.Excluido).HasColumnType("bit").HasDefaultValue(false);

            builder.HasOne(i => i.Imagem)
              .WithMany()
              .HasForeignKey(i => i.ImagemId)
              .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(i => i.ImagemId);
        }
    }
}
