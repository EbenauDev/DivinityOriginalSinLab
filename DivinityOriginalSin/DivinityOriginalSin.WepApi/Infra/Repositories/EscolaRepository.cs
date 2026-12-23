using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra.Repositories
{
    public class EscolaRepository : IEscolaRepository
    {
        private readonly DivinityDbContext _context;

        public EscolaRepository(DivinityDbContext context)
        {
            _context = context;
        }

        public async Task<Resultado<Escola, Falha>> AdicionarAsync(Escola escola)
        {
            await _context.Escolas.AddAsync(escola);
            await _context.SaveChangesAsync();
            return escola;

        }

        public async Task<Resultado<Escola, Falha>> AtualizarAsync(Escola escola)
        {
            _context.Escolas.Update(escola);
            await _context.SaveChangesAsync();
            return escola;
        }

        public async Task<Resultado<Escola, Falha>> ObterPorIdAsync(int id)
        {
            var escola = await _context.Escolas
                .Include(e => e.LivrosDeHabilidade).Where(e => !e.Excluido)
                .Include(e => e.PergaminhosDeHabilidade).Where(e => !e.Excluido)
                .FirstOrDefaultAsync(e => e.Id == id && !e.Excluido);

            if (escola is null)
            {
                return Falha.Nova(nameof(ObterPorIdAsync), "Escola não encontrada.");
            }
            return escola;
        }

        public async Task<Resultado<IEnumerable<Escola>, Falha>> ObterTodasAsync()
        {
            var escolas = await _context.Escolas
                 .AsNoTracking()
                 .Where(e => !e.Excluido)
                 .Include(e => e.LivrosDeHabilidade).Where(e => !e.Excluido)
                 .Include(e => e.PergaminhosDeHabilidade).Where(e => !e.Excluido)
                 .ToListAsync();

            return escolas.ToList();
        }

        public async Task<Resultado<Escola, Falha>> RemoverAsync(Escola escola)
        {
            _context.Escolas.Update(escola);
            await _context.SaveChangesAsync();
            return escola;
        }
    }
}
