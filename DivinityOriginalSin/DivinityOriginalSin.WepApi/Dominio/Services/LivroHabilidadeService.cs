using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositories;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public class LivroHabilidadeService : ILivroHabilidadeService
    {
        private readonly ILivroHabilidadeRepository _livroHabilidadeRepository;

        public LivroHabilidadeService(ILivroHabilidadeRepository livroHabilidadeRepository)
        {
            _livroHabilidadeRepository = livroHabilidadeRepository;
        }


        public async Task<Resultado<LivroHabilidade, Falha>> AtualizarLivroHabilidadeAsync(LivroHabilidadeModel livroHabilidade)
        {
            var livroExistente = await _livroHabilidadeRepository.ObterPorIdAsync(livroHabilidade.Id);
            if (livroExistente.EhFalha)
            {
                return livroExistente.Falha;
            }

            var livroAtualizado = await _livroHabilidadeRepository.AtualizarAsync(
                livroExistente.Sucesso.Atualizar(livroHabilidade.Titulo, livroHabilidade.Descricao, livroHabilidade.Valor, livroHabilidade.Nivel, livroHabilidade.NivelExigido, livroHabilidade.EscolaId)
            );

            return livroAtualizado;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> NovoLivroHabilidadeAsync(LivroHabilidadeModel livroHabilidade)
        {
            var novoLivro = await _livroHabilidadeRepository.AdicionarAsync(
                LivroHabilidade.Nova(livroHabilidade.Titulo, livroHabilidade.Descricao, livroHabilidade.Valor, livroHabilidade.Nivel, livroHabilidade.NivelExigido, livroHabilidade.EscolaId)
            );

            return novoLivro;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> ObterLivroHabilidadePorIdAsync(int livroHabilidadeId)
        {
            var livroExistente = await _livroHabilidadeRepository.ObterPorIdAsync(livroHabilidadeId);
            if (livroExistente.EhFalha)
            {
                return livroExistente.Falha;
            }
            return livroExistente.Sucesso;
        }

        public async Task<Resultado<LivroHabilidade, Falha>> RemoverLivroHabilidadeAsync(int livroHabilidadeId)
        {
            var livroExistente = await _livroHabilidadeRepository.ObterPorIdAsync(livroHabilidadeId);
            if (livroExistente.EhFalha)
            {
                return livroExistente.Falha;
            }

            livroExistente.Sucesso.Excluir();

            var livroRemovido = await _livroHabilidadeRepository.RemoverAsync(livroExistente.Sucesso);
            return livroRemovido;
        }
    }
}
