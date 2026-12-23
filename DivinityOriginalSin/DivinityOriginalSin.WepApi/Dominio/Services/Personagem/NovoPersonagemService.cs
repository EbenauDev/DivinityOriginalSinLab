using System;
using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Core;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra.Repositories;

namespace DivinityOriginalSin.WepApi.Dominio.Services.Personagem;

public interface INovoPersonagemService
{
    Task<Resultado<Entidades.Personagem, Falha>> NovoPersonagemAsync(NovoPersonagemModel personagem);
}

public class NovoPersonagemService : INovoPersonagemService
{
    private readonly IPersonagemRepository _personagemRepository;

    public NovoPersonagemService(IPersonagemRepository personagemRepository)
    {
        _personagemRepository = personagemRepository;
    }

    public async Task<Resultado<Entidades.Personagem, Falha>> NovoPersonagemAsync(NovoPersonagemModel personagem)
    {
        var novo = Entidades.Personagem.NovoJogador(personagem.Nome, personagem.Descricao, personagem.Valor, personagem.Atitude, personagem.Nivel);
        return await _personagemRepository.AdicionarAsync(novo.DefinirImagem(Imagem.Nova(personagem.Imagem, contentType: personagem.ImagemContentType)));
    }
}
