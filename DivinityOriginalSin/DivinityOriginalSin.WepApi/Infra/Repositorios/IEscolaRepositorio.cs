using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Infra.Repositorios
{
    public interface IEscolaRepositorio
    {
        Task<Resultado<Escola, Falha>> ObterPorIdAsync(int id);
        Task<Resultado<IEnumerable<Escola>, Falha>> ObterTodasAsync();
        Task<Resultado<Escola, Falha>> AdicionarAsync(Escola escola);
        Task<Resultado<Escola, Falha>> AtualizarAsync(Escola escola);
        Task<Resultado<Escola, Falha>> RemoverAsync(Escola escola);
    }
}
