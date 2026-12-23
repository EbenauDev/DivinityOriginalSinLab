using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public interface ILivroHabilidadeService
    {
        Task<Resultado<LivroHabilidade, Falha>> ObterLivroHabilidadePorIdAsync(int livroHabilidadeId);
        Task<Resultado<LivroHabilidade, Falha>> NovoLivroHabilidadeAsync(LivroHabilidadeModel livroHabilidade);
        Task<Resultado<LivroHabilidade, Falha>> AtualizarLivroHabilidadeAsync(LivroHabilidadeModel livroHabilidade);
        Task<Resultado<LivroHabilidade, Falha>> RemoverLivroHabilidadeAsync(int livroHabilidadeId);
    }
}
