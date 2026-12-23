using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositories;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public class PergaminhoHabilidadeService : IPergaminhoHabilidadeService
    {
        private readonly IPergaminhoHabilidadeRepository _pergaminhoHabilidadeRepository;

        public PergaminhoHabilidadeService(IPergaminhoHabilidadeRepository pergaminhoHabilidadeRepository)
        {
            _pergaminhoHabilidadeRepository = pergaminhoHabilidadeRepository;
        }


        public async Task<Resultado<PergaminhoHabilidade, Falha>> AtualizarPergaminhoHabilidadeAsync(PergaminhoHabilidadeModel pergaminhoHabilidade)
        {
            var pergaminhoExistente = await _pergaminhoHabilidadeRepository.ObterPorIdAsync(pergaminhoHabilidade.Id);
            if (pergaminhoExistente.EhFalha)
            {
                return pergaminhoExistente.Falha;
            }

            var pergaminhoAtualizado = await _pergaminhoHabilidadeRepository.AtualizarAsync(
                pergaminhoExistente.Sucesso.Atualizar(pergaminhoHabilidade.Titulo, pergaminhoHabilidade.Descricao, pergaminhoHabilidade.Valor, pergaminhoHabilidade.NivelExigido, pergaminhoHabilidade.EscolaId)
            );

            return pergaminhoAtualizado;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> NovoPergaminhoHabilidadeAsync(PergaminhoHabilidadeModel pergaminhoHabilidade)
        {
            var novoPergaminho = await _pergaminhoHabilidadeRepository.AdicionarAsync(
                PergaminhoHabilidade.Nova(pergaminhoHabilidade.Titulo, pergaminhoHabilidade.Descricao, pergaminhoHabilidade.Valor, pergaminhoHabilidade.NivelExigido, pergaminhoHabilidade.EscolaId)
            );

            return novoPergaminho;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> ObterPergaminhoHabilidadePorIdAsync(int pergaminhoHabilidadeId)
        {
            var pergaminhoExistente = await _pergaminhoHabilidadeRepository.ObterPorIdAsync(pergaminhoHabilidadeId);
            if (pergaminhoExistente.EhFalha)
            {
                return pergaminhoExistente.Falha;
            }
            return pergaminhoExistente.Sucesso;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> RemoverPergaminhoHabilidadeAsync(int pergaminhoHabilidadeId)
        {
            var pergaminhoExistente = await _pergaminhoHabilidadeRepository.ObterPorIdAsync(pergaminhoHabilidadeId);
            if (pergaminhoExistente.EhFalha)
            {
                return pergaminhoExistente.Falha;
            }

            pergaminhoExistente.Sucesso.Excluir();

            var pergaminhoRemovido = await _pergaminhoHabilidadeRepository.RemoverAsync(pergaminhoExistente.Sucesso);
            return pergaminhoRemovido;
        }
    }
}
