using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositorios;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public class PergaminhoHabilidadeServico : IPergaminhoHabilidadeServico
    {
        private readonly IPergaminhoHabilidadeRepositorio _pergaminhoHabilidadeRepositorio;

        public PergaminhoHabilidadeServico(IPergaminhoHabilidadeRepositorio pergaminhoHabilidadeRepositorio)
        {
            _pergaminhoHabilidadeRepositorio = pergaminhoHabilidadeRepositorio;
        }


        public async Task<Resultado<PergaminhoHabilidade, Falha>> AtualizarPergaminhoHabilidadeAsync(PergaminhoHabilidadeModel pergaminhoHabilidade)
        {
            var pergaminhoExistente = await _pergaminhoHabilidadeRepositorio.ObterPorIdAsync(pergaminhoHabilidade.Id);
            if (pergaminhoExistente.EhFalha)
            {
                return pergaminhoExistente.Falha;
            }

            var pergaminhoAtualizado = await _pergaminhoHabilidadeRepositorio.AtualizarAsync(
                pergaminhoExistente.Sucesso.Atualizar(pergaminhoHabilidade.Titulo, pergaminhoHabilidade.Descricao, pergaminhoHabilidade.Valor, pergaminhoHabilidade.NivelExigido, pergaminhoHabilidade.EscolaId)
            );

            return pergaminhoAtualizado;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> NovoPergaminhoHabilidadeAsync(PergaminhoHabilidadeModel pergaminhoHabilidade)
        {
            var novoPergaminho = await _pergaminhoHabilidadeRepositorio.AdicionarAsync(
                PergaminhoHabilidade.Nova(pergaminhoHabilidade.Titulo, pergaminhoHabilidade.Descricao, pergaminhoHabilidade.Valor, pergaminhoHabilidade.NivelExigido, pergaminhoHabilidade.EscolaId)
            );

            return novoPergaminho;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> ObterPergaminhoHabilidadePorIdAsync(int pergaminhoHabilidadeId)
        {
            var pergaminhoExistente = await _pergaminhoHabilidadeRepositorio.ObterPorIdAsync(pergaminhoHabilidadeId);
            if (pergaminhoExistente.EhFalha)
            {
                return pergaminhoExistente.Falha;
            }
            return pergaminhoExistente.Sucesso;
        }

        public async Task<Resultado<PergaminhoHabilidade, Falha>> RemoverPergaminhoHabilidadeAsync(int pergaminhoHabilidadeId)
        {
            var pergaminhoExistente = await _pergaminhoHabilidadeRepositorio.ObterPorIdAsync(pergaminhoHabilidadeId);
            if (pergaminhoExistente.EhFalha)
            {
                return pergaminhoExistente.Falha;
            }

            pergaminhoExistente.Sucesso.Excluir();

            var pergaminhoRemovido = await _pergaminhoHabilidadeRepositorio.RemoverAsync(pergaminhoExistente.Sucesso);
            return pergaminhoRemovido;
        }
    }
}
