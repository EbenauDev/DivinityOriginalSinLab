using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps
{
    public class PergaminhoHabilidadeMap : IEntityTypeConfiguration<PergaminhoHabilidade>
    {
        public void Configure(EntityTypeBuilder<PergaminhoHabilidade> builder)
        {
            builder.Property(b => b.Id);

            builder.Property(b => b.Titulo).IsRequired().HasColumnType("varchar(200)");

            builder.Property(b => b.Descricao).IsRequired().HasColumnType("varchar(500)");

            builder.Property(b => b.NivelExigido).HasColumnType("int").IsRequired();

            // Correção: declara explicitamente a coluna FK EscolaId para manter consistência com as demais
            // propriedades mapeadas e com o relacionamento declarado em EscolaMap (antes era inferida apenas pelo EF Core).
            builder.Property(b => b.EscolaId).IsRequired().HasColumnType("int");

            builder.Property(b => b.CriadoEm).IsRequired().HasColumnType("datetime2");

            builder.Property(b => b.Excluido).HasColumnType("bit").HasDefaultValue(false);

            builder.HasOne(i => i.Imagem)
               .WithMany()
               .HasForeignKey(i => i.ImagemId)
               .OnDelete(DeleteBehavior.SetNull);



            builder.Property(b => b.EscolaId).IsRequired();
        }
    }
}
