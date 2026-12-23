using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositories;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public class EscolaService : IEscolaService
    {
        private readonly IEscolaRepository _escolaRepository;

        public EscolaService(IEscolaRepository escolaRepository)
        {
            _escolaRepository = escolaRepository;
        }


        public async Task<Resultado<Escola, Falha>> AtualizarEscolaAsync(EscolaModel escola)
        {
            var escolaExistente = await _escolaRepository.ObterPorIdAsync(escola.Id);
            if(escolaExistente.EhFalha)
            {
                return escolaExistente.Falha;
            }

            var escolaAtualizada = await _escolaRepository.AtualizarAsync(
                escolaExistente.Sucesso.Atualizar(escola.Titulo, escola.Descricao)
            );

            return escolaAtualizada;
        }

        public async Task<Resultado<Escola, Falha>> NovaEscolaAsync(EscolaModel escola)
        {
            var novaEscola = await _escolaRepository.AdicionarAsync(Escola.Nova(escola.Titulo, escola.Descricao));

            return novaEscola;
        }

        public async Task<Resultado<Escola, Falha>> ObterEscolaPorIdAsync(int escolaId)
        {
            var escolaExistente = await _escolaRepository.ObterPorIdAsync(escolaId);
            if (escolaExistente.EhFalha)
            {
                return escolaExistente.Falha;
            }
            return escolaExistente.Sucesso;
        }

        public async Task<Resultado<IEnumerable<Escola>, Falha>> ObterTodasAsEscolas()
        {
            return await _escolaRepository.ObterTodasAsync();
        }

        public async Task<Resultado<Escola, Falha>> RemoverEscolaAsync(int escolaId)
        {
            var escolaExistente = await _escolaRepository.ObterPorIdAsync(escolaId);
            if (escolaExistente.EhFalha)
            {
                return escolaExistente.Falha;
            }

            escolaExistente.Sucesso.Excluir();

            var escolaRemovida = await _escolaRepository.RemoverAsync(escolaExistente.Sucesso);
            return escolaRemovida;
        }
    }
}
