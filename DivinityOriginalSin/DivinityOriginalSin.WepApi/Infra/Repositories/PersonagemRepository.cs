using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra.Repositories
{
    public class PersonagemRepository : IPersonagemRepository
    {
        private readonly DivinityDbContext _context;

        public PersonagemRepository(DivinityDbContext context)
        {
            _context = context;
        }

        public async Task<Resultado<Personagem, Falha>> AdicionarAsync(Personagem personagem)
        {
            await _context.Personagens.AddAsync(personagem);
            await _context.SaveChangesAsync();
            return personagem;
        }

        public async Task<Resultado<Personagem, Falha>> AtualizarAsync(Personagem personagem)
        {
            _context.Personagens.Update(personagem);
            await _context.SaveChangesAsync();
            return personagem;
        }

        public async Task<Resultado<Personagem, Falha>> ObterPorIdAsync(int id)
        {
            var personagem = await _context.Personagens
                .Include(p => p.Imagem)
                .FirstOrDefaultAsync(p => p.Id == id && !p.Excluido);

            if (personagem is null)
            {
                return Falha.Nova(nameof(ObterPorIdAsync), "Personagem não encontrado.");
            }
            return personagem;
        }

        public async Task<Resultado<IEnumerable<Personagem>, Falha>> ObterTodasAsync()
        {
            var personagens = await _context.Personagens
                 .AsNoTracking()
                 .Where(p => !p.Excluido)
                 .Include(p => p.Imagem)
                 .ToListAsync();

            return personagens;
        }

        public async Task<Resultado<Personagem, Falha>> RemoverAsync(Personagem personagem)
        {
            _context.Personagens.Update(personagem);
            await _context.SaveChangesAsync();
            return personagem;
        }
    }
}