using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class InventarioMap : IEntityTypeConfiguration<Inventario>
    {
        public void Configure(EntityTypeBuilder<Inventario> builder)
        {
            builder.Property(b => b.Id);
        }
    }
}
