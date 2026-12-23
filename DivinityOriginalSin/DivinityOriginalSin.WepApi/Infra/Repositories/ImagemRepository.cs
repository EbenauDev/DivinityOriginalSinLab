using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DivinityOriginalSin.WepApi.Infra.Repositories
{
    public class ImagemRepository : IImagemRepository
    {
        private readonly DivinityDbContext _context;

        public ImagemRepository(DivinityDbContext context)
        {
            _context = context;
        }

        public async Task<Resultado<Imagem, Falha>> AdicionarAsync(Imagem imagem)
        {
            await _context.Imagens.AddAsync(imagem);
            await _context.SaveChangesAsync();
            return imagem;
        }

        public async Task<Resultado<Imagem, Falha>> AtualizarAsync(Imagem imagem)
        {
            _context.Imagens.Update(imagem);
            await _context.SaveChangesAsync();
            return imagem;
        }

        public async Task<Resultado<Imagem, Falha>> ObterPorIdAsync(int id)
        {
            var imagem = await _context.Imagens
                .FirstOrDefaultAsync(i => i.Id == id && !i.Excluido);

            if (imagem is null)
            {
                return Falha.Nova(nameof(ObterPorIdAsync), "Imagem não encontrada.");
            }
            return imagem;
        }

        public async Task<Resultado<IEnumerable<Imagem>, Falha>> ObterTodasAsync()
        {
            var imagens = await _context.Imagens
                 .AsNoTracking()
                 .Where(i => !i.Excluido)
                 .ToListAsync();

            return imagens;
        }

        public async Task<Resultado<Imagem, Falha>> RemoverAsync(Imagem imagem)
        {
            _context.Imagens.Update(imagem);
            await _context.SaveChangesAsync();
            return imagem;
        }
    }
}