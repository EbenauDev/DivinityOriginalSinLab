using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;


public enum ETipoItem
{
    Arma = 1,
    Armadura = 2,
    Pocao = 3,
    Livro = 4,
    Pergaminho = 5,
    Amuleto = 6,
    Anel = 7,
}

public abstract class Item : Entity
{
    protected Item(string titulo, string descricao, int valor)
    {
        Titulo = titulo;
        Descricao = descricao;
        Valor = valor;
    }

    public int? ImagemId { get; private set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int Valor { get; set; }

    public Imagem? Imagem { get; private set; }

    public ETipoItem TipoItem { get; protected set; }

    public virtual Item DefinirImagem(int imagemId, Imagem imagem)
    {
        ImagemId = imagemId;
        Imagem = imagem;
        return this;
    }
}

