using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositorios;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public class PocaoServico : IPocaoServico
    {
        private readonly IPocaoRepositorio _pocaoRepositorio;

        public PocaoServico(IPocaoRepositorio pocaoRepositorio)
        {
            _pocaoRepositorio = pocaoRepositorio;
        }


        public async Task<Resultado<Pocao, Falha>> AtualizarPocaoAsync(PocaoModel pocao)
        {
            var pocaoExistente = await _pocaoRepositorio.ObterPorIdAsync(pocao.Id);
            if (pocaoExistente.EhFalha)
            {
                return pocaoExistente.Falha;
            }

            var pocaoAtualizada = await _pocaoRepositorio.AtualizarAsync(
                pocaoExistente.Sucesso.Atualizar(pocao.Titulo, pocao.Descricao, pocao.Valor, pocao.Peso, pocao.Tipo)
            );

            return pocaoAtualizada;
        }

        public async Task<Resultado<Pocao, Falha>> NovoPocaoAsync(PocaoModel pocao)
        {
            var novaPocao = await _pocaoRepositorio.AdicionarAsync(
                Pocao.Nova(pocao.Titulo, pocao.Descricao, pocao.Valor, pocao.Peso, pocao.Tipo)
            );

            return novaPocao;
        }

        public async Task<Resultado<Pocao, Falha>> ObterPocaoPorIdAsync(int pocaoId)
        {
            var pocaoExistente = await _pocaoRepositorio.ObterPorIdAsync(pocaoId);
            if (pocaoExistente.EhFalha)
            {
                return pocaoExistente.Falha;
            }
            return pocaoExistente.Sucesso;
        }

        public async Task<Resultado<Pocao, Falha>> RemoverPocaoAsync(int pocaoId)
        {
            var pocaoExistente = await _pocaoRepositorio.ObterPorIdAsync(pocaoId);
            if (pocaoExistente.EhFalha)
            {
                return pocaoExistente.Falha;
            }

            pocaoExistente.Sucesso.Excluir();

            var pocaoRemovida = await _pocaoRepositorio.RemoverAsync(pocaoExistente.Sucesso);
            return pocaoRemovida;
        }
    }
}
