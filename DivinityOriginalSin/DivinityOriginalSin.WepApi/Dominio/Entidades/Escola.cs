using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public class Escola : Entity
{
    public Escola(string titulo, string descricao)
    {
        Titulo = titulo;
        Descricao = descricao;
        CriadoEm = DateTime.Now;
        Excluido = false;
    }


    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }

    public List<LivroHabilidade> LivrosDeHabilidade { get; private set; } = new();
    public List<PergaminhoHabilidade> PergaminhosDeHabilidade { get; private set; } = new();

    public bool Excluido { get; private set; } = false;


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

    public Escola Excluir()
    {
        Excluido = true;
        return this;
    }
}
