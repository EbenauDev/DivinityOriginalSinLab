using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositories;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public class PocaoService : IPocaoService
    {
        private readonly IPocaoRepository _pocaoRepository;

        public PocaoService(IPocaoRepository pocaoRepository)
        {
            _pocaoRepository = pocaoRepository;
        }


        public async Task<Resultado<Pocao, Falha>> AtualizarPocaoAsync(PocaoModel pocao)
        {
            var pocaoExistente = await _pocaoRepository.ObterPorIdAsync(pocao.Id);
            if (pocaoExistente.EhFalha)
            {
                return pocaoExistente.Falha;
            }

            var pocaoAtualizada = await _pocaoRepository.AtualizarAsync(
                pocaoExistente.Sucesso.Atualizar(pocao.Titulo, pocao.Descricao, pocao.Valor, pocao.Peso, pocao.Tipo)
            );

            return pocaoAtualizada;
        }

        public async Task<Resultado<Pocao, Falha>> NovoPocaoAsync(PocaoModel pocao)
        {
            var novaPocao = await _pocaoRepository.AdicionarAsync(
                Pocao.Nova(pocao.Titulo, pocao.Descricao, pocao.Valor, pocao.Peso, pocao.Tipo)
            );

            return novaPocao;
        }

        public async Task<Resultado<Pocao, Falha>> ObterPocaoPorIdAsync(int pocaoId)
        {
            var pocaoExistente = await _pocaoRepository.ObterPorIdAsync(pocaoId);
            if (pocaoExistente.EhFalha)
            {
                return pocaoExistente.Falha;
            }
            return pocaoExistente.Sucesso;
        }

        public async Task<Resultado<Pocao, Falha>> RemoverPocaoAsync(int pocaoId)
        {
            var pocaoExistente = await _pocaoRepository.ObterPorIdAsync(pocaoId);
            if (pocaoExistente.EhFalha)
            {
                return pocaoExistente.Falha;
            }

            pocaoExistente.Sucesso.Excluir();

            var pocaoRemovida = await _pocaoRepository.RemoverAsync(pocaoExistente.Sucesso);
            return pocaoRemovida;
        }
    }
}
