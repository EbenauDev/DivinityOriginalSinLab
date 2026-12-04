using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Infra.Repositorios
{
    public interface IPocaoRepositorio
    {
        Task<Resultado<Pocao, Falha>> ObterPorIdAsync(int id);
        Task<Resultado<IEnumerable<Pocao>, Falha>> ObterTodosAsync();
        Task<Resultado<Pocao, Falha>> AdicionarAsync(Pocao pocao);
        Task<Resultado<Pocao, Falha>> AtualizarAsync(Pocao pocao);
        Task<Resultado<Pocao, Falha>> RemoverAsync(Pocao pocao);
    }
}
