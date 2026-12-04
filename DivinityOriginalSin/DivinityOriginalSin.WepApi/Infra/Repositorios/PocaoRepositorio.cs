using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra.Repositorios
{
    public class PocaoRepositorio : IPocaoRepositorio
    {
        private readonly DivinityDbContext _context;

        public PocaoRepositorio(DivinityDbContext context)
        {
            _context = context;
        }

        public async Task<Resultado<Pocao, Falha>> AdicionarAsync(Pocao pocao)
        {
            await _context.Pocoes.AddAsync(pocao);
            await _context.SaveChangesAsync();
            return pocao;
        }

        public async Task<Resultado<Pocao, Falha>> AtualizarAsync(Pocao pocao)
        {
            _context.Pocoes.Update(pocao);
            await _context.SaveChangesAsync();
            return pocao;
        }

        public async Task<Resultado<Pocao, Falha>> ObterPorIdAsync(int id)
        {
            var pocao = await _context.Pocoes
                .Where(p => !p.Excluido)
                .FirstOrDefaultAsync(p => p.Id == id && !p.Excluido);

            if (pocao is null)
            {
                return Falha.Nova(nameof(ObterPorIdAsync), "Pocão não encontrada.");
            }
            return pocao;
        }

        public async Task<Resultado<IEnumerable<Pocao>, Falha>> ObterTodosAsync()
        {
            var poeas = await _context.Pocoes
                 .AsNoTracking()
                 .Where(p => !p.Excluido)
                 .ToListAsync();

            return poeas;
        }

        public async Task<Resultado<Pocao, Falha>> RemoverAsync(Pocao pocao)
        {
            // Soft delete: marca o registro como excluído em vez de removê-lo fisicamente do banco.
            // Mantém consistência com os demais métodos, que filtram por !Excluido.
            pocao.Excluido = true;
            _context.Pocoes.Update(pocao);
            await _context.SaveChangesAsync();
            return pocao;
        }
    }
}
