using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public interface IImagemService
    {
        Task<Resultado<Imagem, Falha>> ObterImagemPorIdAsync(int imagemId);
        Task<Resultado<IEnumerable<Imagem>, Falha>> ObterTodasAsImagensAsync();
        Task<Resultado<Imagem, Falha>> NovaImagemAsync(Imagem imagem);
        Task<Resultado<Imagem, Falha>> AtualizarImagemAsync(Imagem imagem);
        Task<Resultado<Imagem, Falha>> RemoverImagemAsync(int imagemId);
    }
}