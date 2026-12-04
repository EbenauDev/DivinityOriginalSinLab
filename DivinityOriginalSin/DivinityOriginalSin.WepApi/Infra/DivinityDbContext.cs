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

        public DbSet<Escola> Escolas { get; set; }
        public DbSet<LivroHabilidade> LivrosHabilidades { get; set; }
        public DbSet<PergaminhoHabilidade> PergaminhosHabilidades { get; set; }

        public DbSet<Pocao> Pocoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EscolaMap());
            modelBuilder.ApplyConfiguration(new LivroHabilidadeMap());
            modelBuilder.ApplyConfiguration(new PergaminhoHabilidadeMap());
            modelBuilder.ApplyConfiguration(new PocaoMap());

        }
    }
}
