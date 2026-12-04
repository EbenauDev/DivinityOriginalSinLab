using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositorios;

namespace DivinityOriginalSin.WepApi.Dominio.Servicos
{
    public class LivroHabilidadeServico : ILivroHabilidadeServico
    {
        private readonly ILivroHabilidadeRepositorio _livroHabilidadeRepositorio;

        public LivroHabilidadeServico(ILivroHabilidadeRepositorio livroHabilidadeRepositorio)
        {
            _livroHabilidadeRepositorio = livroHabilidadeRepositorio;
        }


        public async Task<Resultado<LivroHabilidade, Falha>> AtualizarLivroHabilidadeAsync(LivroHabilidadeModel livroHabilidade)
        {
            var livroExistente = await _livroHabilidadeRepositorio.ObterPorIdAsync(livroHabilidade.Id);
            if (livroExistente.EhFalha)
            {
                return livroExistente.Falha;
            }

            var livroAtualizado = await _livroHabilidadeRepositorio.AtualizarAsync(
                livroExistente.Sucesso.Atualizar(livroHabilidade.Titulo, livroHabilidade.Descricao, livroHabilidade.Valor, livroHabilidade.Nivel, livroHabilidade.NivelExigido, livroHabilidade.EscolaId)
            );

            return livroAtualizado;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> NovoLivroHabilidadeAsync(LivroHabilidadeModel livroHabilidade)
        {
            var novoLivro = await _livroHabilidadeRepositorio.AdicionarAsync(
                LivroHabilidade.Nova(livroHabilidade.Titulo, livroHabilidade.Descricao, livroHabilidade.Valor, livroHabilidade.Nivel, livroHabilidade.NivelExigido, livroHabilidade.EscolaId)
            );

            return novoLivro;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> ObterLivroHabilidadePorIdAsync(int livroHabilidadeId)
        {
            var livroExistente = await _livroHabilidadeRepositorio.ObterPorIdAsync(livroHabilidadeId);
            if (livroExistente.EhFalha)
            {
                return livroExistente.Falha;
            }
            return livroExistente.Sucesso;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> RemoverLivroHabilidadeAsync(int livroHabilidadeId)
        {
            var livroExistente = await _livroHabilidadeRepositorio.ObterPorIdAsync(livroHabilidadeId);
            if (livroExistente.EhFalha)
            {
                return livroExistente.Falha;
            }

            livroExistente.Sucesso.Excluir();

            var livroRemovido = await _livroHabilidadeRepositorio.RemoverAsync(livroExistente.Sucesso);
            return livroRemovido;
        }
    }
}
