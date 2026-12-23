using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositories;

namespace DivinityOriginalSin.WepApi.Dominio.Services
{
    public class ImagemService : IImagemService
    {
        private readonly IImagemRepository _imagemRepository;

        public ImagemService(IImagemRepository imagemRepository)
        {
            _imagemRepository = imagemRepository;
        }

        public async Task<Resultado<Imagem, Falha>> AtualizarImagemAsync(Imagem imagem)
        {
            var imagemExistente = await _imagemRepository.ObterPorIdAsync(imagem.Id);
            if (imagemExistente.EhFalha)
            {
                return imagemExistente.Falha;
            }

            var imagemAtualizada = await _imagemRepository.AtualizarAsync(
                imagemExistente.Sucesso.Atualizar(imagem.Dados, imagem.ContentType)
            );

            return imagemAtualizada;
        }

        public async Task<Resultado<Imagem, Falha>> NovaImagemAsync(Imagem imagem)
        {
            var novaImagem = await _imagemRepository.AdicionarAsync(imagem);

            return novaImagem;
        }

        public async Task<Resultado<Imagem, Falha>> ObterImagemPorIdAsync(int imagemId)
        {
            var imagemExistente = await _imagemRepository.ObterPorIdAsync(imagemId);
            if (imagemExistente.EhFalha)
            {
                return imagemExistente.Falha;
            }
            return imagemExistente.Sucesso;
        }

        public async Task<Resultado<IEnumerable<Imagem>, Falha>> ObterTodasAsImagensAsync()
        {
            return await _imagemRepository.ObterTodasAsync();
        }

        public async Task<Resultado<Imagem, Falha>> RemoverImagemAsync(int imagemId)
        {
            var imagemExistente = await _imagemRepository.ObterPorIdAsync(imagemId);
            if (imagemExistente.EhFalha)
            {
                return imagemExistente.Falha;
            }

            imagemExistente.Sucesso.Excluir();

            var imagemRemovida = await _imagemRepository.RemoverAsync(imagemExistente.Sucesso);
            return imagemRemovida;
        }
    }
}