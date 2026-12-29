using System;
using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Personagem;

public class Personagem : Entity
{
    private Personagem()
    {
        
    }

    public Personagem(int id, string nome, int nivel, int atitude, int gold, AtributosPersonagem atributos, FotoPersonagem foto = null)
    {
        Id = id;
        Nome = nome;
        Nivel = nivel;
        Atitude = atitude;
        Gold = gold;
        Atributos = atributos;
        CriadoEm = DateTime.Now;
        Foto = foto;
    }

    public string Nome { get; set; }
    public int Nivel { get; set; }
    public int Atitude { get; set; }
    public int Gold { get; set; }
    public AtributosPersonagem Atributos { get; set; }
    public FotoPersonagem? Foto { get; set;}

}
