using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Infra.Repositories
{
    public interface IImagemRepository
    {
        Task<Resultado<Imagem, Falha>> ObterPorIdAsync(int id);
        Task<Resultado<IEnumerable<Imagem>, Falha>> ObterTodasAsync();
        Task<Resultado<Imagem, Falha>> AdicionarAsync(Imagem imagem);
        Task<Resultado<Imagem, Falha>> AtualizarAsync(Imagem imagem);
        Task<Resultado<Imagem, Falha>> RemoverAsync(Imagem imagem);
    }
}