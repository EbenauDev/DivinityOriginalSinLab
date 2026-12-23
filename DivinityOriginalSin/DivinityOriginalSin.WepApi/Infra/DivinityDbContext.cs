using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra
{
    public class DivinityDbContext : DbContext
    {
        public DivinityDbContext(DbContextOptions<DivinityDbContext> options) : base(options)
        {

        }

        public DbSet<Imagem> Imagens { get; set; }
        public DbSet<Escola> Escolas { get; set; }
        public DbSet<LivroHabilidade> LivrosHabilidades { get; set; }
        public DbSet<PergaminhoHabilidade> PergaminhosHabilidades { get; set; }
        public DbSet<Pocao> Pocoes { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<InventarioItem> InventarioItens { get; set; }

        public DbSet<Personagem> Personagens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ImagemMap());
            modelBuilder.ApplyConfiguration(new EscolaMap());
            modelBuilder.ApplyConfiguration(new LivroHabilidadeMap());
            modelBuilder.ApplyConfiguration(new PergaminhoHabilidadeMap());
            modelBuilder.ApplyConfiguration(new PocaoMap());
            modelBuilder.ApplyConfiguration(new PersonagemMap());
            modelBuilder.ApplyConfiguration(new InventarioMap());
            modelBuilder.ApplyConfiguration(new InventarioItemMap());

        }
    }
}
