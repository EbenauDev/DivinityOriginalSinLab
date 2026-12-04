using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public interface IEscolaServico
    {
        Task<Resultado<Escola, Falha>> ObterEscolaPorIdAsync(int escolaId);
        Task<Resultado<IEnumerable<Escola>, Falha>> ObterTodasAsEscolas();
        Task<Resultado<Escola, Falha>> NovaEscolaAsync(EscolaModel escola);
        Task<Resultado<Escola, Falha>> AtualizarEscolaAsync(EscolaModel escola);
        Task<Resultado<Escola, Falha>> RemoverEscolaAsync(int escolaId);

    }
}
