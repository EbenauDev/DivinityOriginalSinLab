using System;
using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Personagem;

public class FotoPersonagem : Entity
{
    private FotoPersonagem()
    {

    }

    public FotoPersonagem(int id, int personagemId, byte[] imagem)
    {
        Id = id;
        PersonagemId = personagemId;
        Imagem = imagem;
        CriadoEm = DateTime.Now;
    }


    public int PersonagemId { get; set; }
    public byte[] Imagem { get; set; }
}
