using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Infra.Repositorios
{
    public interface ILivroHabilidadeRepositorio
    {
        Task<Resultado<LivroHabilidade, Falha>> ObterPorIdAsync(int id);
        Task<Resultado<IEnumerable<LivroHabilidade>, Falha>> ObterTodosAsync();
        Task<Resultado<LivroHabilidade, Falha>> AdicionarAsync(LivroHabilidade livroHabilidade);
        Task<Resultado<LivroHabilidade, Falha>> AtualizarAsync(LivroHabilidade livroHabilidade);
        Task<Resultado<LivroHabilidade, Falha>> RemoverAsync(LivroHabilidade livroHabilidade);
    }
}
