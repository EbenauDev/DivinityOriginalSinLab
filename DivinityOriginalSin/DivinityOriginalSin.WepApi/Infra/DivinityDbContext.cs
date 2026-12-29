using DivinityOriginalSin.WepApi.Dominio.Personagem;
using DivinityOriginalSin.WepApi.Infra.EntityFrameworkMaps;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra
{
    public class DivinityDbContext : DbContext
    {
        public DivinityDbContext(DbContextOptions<DivinityDbContext> options) : base(options)
        {


        }

        public DbSet<Personagem> Personagens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new PersonagemMap());
        }
    }
}
