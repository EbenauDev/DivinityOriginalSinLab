using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositorios;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public class EscolaServico : IEscolaServico
    {
        private readonly IEscolaRepositorio _escolaRepositorio;

        public EscolaServico(IEscolaRepositorio escolaRepositorio)
        {
            _escolaRepositorio = escolaRepositorio;
        }


        public async Task<Resultado<Escola, Falha>> AtualizarEscolaAsync(EscolaModel escola)
        {
            var escolaExistente = await _escolaRepositorio.ObterPorIdAsync(escola.Id);
            if(escolaExistente.EhFalha)
            {
                return escolaExistente.Falha;
            }

            var escolaAtualizada = await _escolaRepositorio.AtualizarAsync(
                escolaExistente.Sucesso.Atualizar(escola.Titulo, escola.Descricao)
            );

            return escolaAtualizada;
        }

        public async Task<Resultado<Escola, Falha>> NovaEscolaAsync(EscolaModel escola)
        {
            var novaEscola = await _escolaRepositorio.AdicionarAsync(Escola.Nova(escola.Titulo, escola.Descricao));

            return novaEscola;
        }

        public async Task<Resultado<Escola, Falha>> ObterEscolaPorIdAsync(int escolaId)
        {
            var escolaExistente = await _escolaRepositorio.ObterPorIdAsync(escolaId);
            if (escolaExistente.EhFalha)
            {
                return escolaExistente.Falha;
            }
            return escolaExistente.Sucesso;
        }

        public async Task<Resultado<IEnumerable<Escola>, Falha>> ObterTodasAsEscolas()
        {
            return await _escolaRepositorio.ObterTodasAsync();
        }

        public async Task<Resultado<Escola, Falha>> RemoverEscolaAsync(int escolaId)
        {
            var escolaExistente = await _escolaRepositorio.ObterPorIdAsync(escolaId);
            if (escolaExistente.EhFalha)
            {
                return escolaExistente.Falha;
            }

            escolaExistente.Sucesso.Excluir();

            var escolaRemovida = await _escolaRepositorio.RemoverAsync(escolaExistente.Sucesso);
            return escolaRemovida;
        }
    }
}
