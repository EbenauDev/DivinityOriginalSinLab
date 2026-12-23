using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class InventarioItemMap : IEntityTypeConfiguration<InventarioItem>
    {
        public void Configure(EntityTypeBuilder<InventarioItem> builder)
        {
            builder.ToTable("InventarioItens");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Quantidade).IsRequired();

            builder.HasOne(i => i.Item)
                .WithMany()
                .HasForeignKey(i => i.ItemId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne<Inventario>()
                .WithMany(i => i.Itens)
                .HasForeignKey(i => i.InventarioId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
