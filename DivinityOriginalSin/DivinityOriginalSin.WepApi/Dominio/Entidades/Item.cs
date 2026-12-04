using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public abstract class Item : Entity
{
    protected Item(string titulo, string descricao, int valor)
    {
        Titulo = titulo;
        Descricao = descricao;
        Valor = valor;
        CriadoEm = DateTime.Now;
        Excluido = false;
    }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int Valor { get; set; }

    public DateTime CriadoEm { get; set; }

    public bool Excluido { get; set; } = false;
}
