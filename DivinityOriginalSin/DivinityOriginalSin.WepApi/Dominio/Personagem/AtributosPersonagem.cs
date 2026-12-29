using System;
using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Personagem;

public class AtributosPersonagem : Entity
{
    private AtributosPersonagem()
    {

    }

    public AtributosPersonagem(int id, int personagemId, int forca, int destreza, int inteligencia, int percepcao, int vida)
    {
        Id = id;
        PersonagemId = personagemId;
        Forca = forca;
        Destreza = destreza;
        Inteligencia = inteligencia;
        Percepcao = percepcao;
        Vida = vida;
        CriadoEm = DateTime.Now;
    }

    public int PersonagemId { get; set; }
    public int Forca { get; set; }
    public int Destreza { get; set; }
    public int Inteligencia { get; set; }
    public int Percepcao { get; set; }
    public int Vida { get; set; }

}
