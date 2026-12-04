using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra.Repositorios
{
    public class PergaminhoHabilidadeRepositorio : IPergaminhoHabilidadeRepositorio
    {
        private readonly DivinityDbContext _context;

        public PergaminhoHabilidadeRepositorio(DivinityDbContext context)
        {
            _context = context;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> AdicionarAsync(PergaminhoHabilidade pergaminhoHabilidade)
        {
            await _context.PergaminhosHabilidades.AddAsync(pergaminhoHabilidade);
            await _context.SaveChangesAsync();
            return pergaminhoHabilidade;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> AtualizarAsync(PergaminhoHabilidade pergaminhoHabilidade)
        {
            _context.PergaminhosHabilidades.Update(pergaminhoHabilidade);
            await _context.SaveChangesAsync();
            return pergaminhoHabilidade;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> ObterPorIdAsync(int id)
        {
            var pergaminhoHabilidade = await _context.PergaminhosHabilidades
                .Include(p => p.Escola).Where(p => !p.Excluido)
                .FirstOrDefaultAsync(p => p.Id == id && !p.Excluido);

            if (pergaminhoHabilidade is null)
            {
                return Falha.Nova(nameof(ObterPorIdAsync), "Pergaminho de habilidade não encontrado.");
            }
            return pergaminhoHabilidade;
        }

        public async Task<Resultado<IEnumerable<PergaminhoHabilidade>, Falha>> ObterTodosAsync()
        {
            var pergaminhosDeHabilidade = await _context.PergaminhosHabilidades
                 .AsNoTracking()
                 .Where(p => !p.Excluido)
                 .Include(p => p.Escola).Where(p => !p.Excluido)
                 .ToListAsync();

            return pergaminhosDeHabilidade;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> RemoverAsync(PergaminhoHabilidade pergaminhoHabilidade)
        {
            pergaminhoHabilidade.Excluido = true;
            _context.PergaminhosHabilidades.Update(pergaminhoHabilidade);
            await _context.SaveChangesAsync();
            return pergaminhoHabilidade;
        }
    }
}
