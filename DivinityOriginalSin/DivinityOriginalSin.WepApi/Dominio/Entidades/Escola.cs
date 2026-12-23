using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public class Escola : Entity
{
    public Escola(string titulo, string descricao)
    {
        Titulo = titulo;
        Descricao = descricao;
        CriadoEm = DateTime.Now;
    }

    public int? ImagemId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;

    public List<LivroHabilidade> LivrosDeHabilidade { get; private set; } = new();
    public List<PergaminhoHabilidade> PergaminhosDeHabilidade { get; private set; } = new();

    public Imagem? Imagem { get; private set; }



    public static Escola Nova(string titulo, string descricao)
    {
        return new Escola(titulo, descricao);
    }

    public Escola Atualizar(string titulo, string descricao)
    {
        Titulo = titulo;
        Descricao = descricao;
        return this;
    }
}
