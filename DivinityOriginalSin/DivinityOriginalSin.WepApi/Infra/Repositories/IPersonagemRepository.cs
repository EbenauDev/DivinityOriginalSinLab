using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Infra.Repositories
{
    public interface IPersonagemRepository
    {
        Task<Resultado<Personagem, Falha>> ObterPorIdAsync(int id);
        Task<Resultado<IEnumerable<Personagem>, Falha>> ObterTodasAsync();
        Task<Resultado<Personagem, Falha>> AdicionarAsync(Personagem personagem);
        Task<Resultado<Personagem, Falha>> AtualizarAsync(Personagem personagem);
        Task<Resultado<Personagem, Falha>> RemoverAsync(Personagem personagem);
    }
}