using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public interface IPocaoServico
    {
        Task<Resultado<Pocao, Falha>> ObterPocaoPorIdAsync(int pocaoId);
        Task<Resultado<Pocao, Falha>> NovoPocaoAsync(PocaoModel pocao);
        Task<Resultado<Pocao, Falha>> AtualizarPocaoAsync(PocaoModel pocao);
        Task<Resultado<Pocao, Falha>> RemoverPocaoAsync(int pocaoId);
    }
}
