using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public interface IPergaminhoHabilidadeServico
    {
        Task<Resultado<PergaminhoHabilidade, Falha>> ObterPergaminhoHabilidadePorIdAsync(int pergaminhoHabilidadeId);
        Task<Resultado<PergaminhoHabilidade, Falha>> NovoPergaminhoHabilidadeAsync(PergaminhoHabilidadeModel pergaminhoHabilidade);
        Task<Resultado<PergaminhoHabilidade, Falha>> AtualizarPergaminhoHabilidadeAsync(PergaminhoHabilidadeModel pergaminhoHabilidade);
        Task<Resultado<PergaminhoHabilidade, Falha>> RemoverPergaminhoHabilidadeAsync(int pergaminhoHabilidadeId);
    }
}
