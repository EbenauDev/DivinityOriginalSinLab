using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class ItemMap : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable("Itens");

            builder.HasDiscriminator<ETipoItem>("TipoItem")
                .HasValue<LivroHabilidade>(ETipoItem.Livro)
                .HasValue<PergaminhoHabilidade>(ETipoItem.Pergaminho)
                .HasValue<Pocao>(ETipoItem.Pocao);

            builder.Property<ETipoItem>("TipoItem").HasConversion<string>();
        }
    }
}
