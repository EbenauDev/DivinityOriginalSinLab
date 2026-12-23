using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Infra.Repositories
{
    public interface IPergaminhoHabilidadeRepository
    {
        Task<Resultado<PergaminhoHabilidade, Falha>> ObterPorIdAsync(int id);
        Task<Resultado<IEnumerable<PergaminhoHabilidade>, Falha>> ObterTodosAsync();
        Task<Resultado<PergaminhoHabilidade, Falha>> AdicionarAsync(PergaminhoHabilidade pergaminhoHabilidade);
        Task<Resultado<PergaminhoHabilidade, Falha>> AtualizarAsync(PergaminhoHabilidade pergaminhoHabilidade);
        Task<Resultado<PergaminhoHabilidade, Falha>> RemoverAsync(PergaminhoHabilidade pergaminhoHabilidade);
    }
}
