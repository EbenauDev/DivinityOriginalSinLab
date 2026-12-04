namespace DivinityOriginalSin.WepApi.Core;

public struct Resultado<TSucesso, TFalha>
{
    public TSucesso Sucesso { get; }

    public TFalha Falha { get; }

    public bool EhFalha { get; }

    public bool EhSucesso => !EhFalha;

    internal Resultado(TSucesso sucesso)
    {
        EhFalha = false;
        Sucesso = sucesso;
        Falha = default(TFalha);
    }

    internal Resultado(TFalha falha)
    {
        EhFalha = true;
        Sucesso = default(TSucesso);
        Falha = falha;
    }

    public static implicit operator Resultado<TSucesso, TFalha>(TFalha falha)
    {
        return new Resultado<TSucesso, TFalha>(falha);
    }

    public static implicit operator Resultado<TSucesso, TFalha>(TSucesso sucesso)
    {
        return new Resultado<TSucesso, TFalha>(sucesso);
    }

    public static Resultado<TSucesso, TFalha> NovoSucesso(TSucesso objeto)
    {
        return objeto;
    }

    public static Resultado<TSucesso, TFalha> NovaFalha(TFalha objeto)
    {
        return objeto;
    }

    public override bool Equals(object obj)
    {
        try
        {
            if (!(obj is Resultado<TSucesso, TFalha> resultado))
            {
                return false;
            }

            return EhSucesso ? Sucesso.Equals(resultado.Sucesso) : Falha.Equals(resultado.Falha);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public override int GetHashCode()
    {
        if (!EhSucesso)
        {
            return Falha.GetHashCode();
        }

        return Sucesso.GetHashCode();
    }

    public static bool operator ==(Resultado<TSucesso, TFalha> a, Resultado<TSucesso, TFalha> b)
    {
        if ((object)a == null && (object)b == null)
        {
            return true;
        }

        if ((object)a == null || (object)b == null)
        {
            return false;
        }

        return a.Equals(b);
    }

    public static bool operator !=(Resultado<TSucesso, TFalha> a, Resultado<TSucesso, TFalha> b)
    {
        return !(a == b);
    }
}
