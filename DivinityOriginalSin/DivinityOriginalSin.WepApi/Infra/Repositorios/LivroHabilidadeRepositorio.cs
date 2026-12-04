using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra.Repositorios
{
    public class LivroHabilidadeRepositorio : ILivroHabilidadeRepositorio
    {
        private readonly DivinityDbContext _context;

        public LivroHabilidadeRepositorio(DivinityDbContext context)
        {
            _context = context;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> AdicionarAsync(LivroHabilidade livroHabilidade)
        {
            await _context.LivrosHabilidades.AddAsync(livroHabilidade);
            await _context.SaveChangesAsync();
            return livroHabilidade;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> AtualizarAsync(LivroHabilidade livroHabilidade)
        {
            _context.LivrosHabilidades.Update(livroHabilidade);
            await _context.SaveChangesAsync();
            return livroHabilidade;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> ObterPorIdAsync(int id)
        {
            var livroHabilidade = await _context.LivrosHabilidades
                .Include(l => l.Escola).Where(l => !l.Excluido)
                .FirstOrDefaultAsync(l => l.Id == id && !l.Excluido);

            if (livroHabilidade is null)
            {
                return Falha.Nova(nameof(ObterPorIdAsync), "Livro de habilidade não encontrada.");
            }
            return livroHabilidade;
        }

        public async Task<Resultado<IEnumerable<LivroHabilidade>, Falha>> ObterTodosAsync()
        {
            var livrosDeHabilidade = await _context.LivrosHabilidades
                 .AsNoTracking()
                 .Where(l => !l.Excluido)
                 .Include(l => l.Escola).Where(l => !l.Excluido)
                 .ToListAsync();

            return livrosDeHabilidade;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> RemoverAsync(LivroHabilidade livroHabilidade)
        {
            // Soft delete: marca o registro como excluído em vez de removê-lo fisicamente do banco.
            // Mantém consistência com os demais métodos, que filtram por !Excluido.
            livroHabilidade.Excluido = true;
            _context.LivrosHabilidades.Update(livroHabilidade);
            await _context.SaveChangesAsync();
            return livroHabilidade;
        }
    }
}
