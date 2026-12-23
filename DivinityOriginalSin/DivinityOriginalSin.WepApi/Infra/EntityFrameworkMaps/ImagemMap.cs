using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class ImagemMap : IEntityTypeConfiguration<Imagem>
    {
        public void Configure(EntityTypeBuilder<Imagem> builder)
        {
            builder.Property(b => b.Id);

            builder.Property(b => b.Dados).IsRequired().HasColumnType("varbinary(max)");

            builder.Property(i => i.ContentType)
               .HasColumnName("ContentType")
               .HasMaxLength(100)        
               .IsRequired()
               .HasDefaultValue("image/png");
        }
    }
}
