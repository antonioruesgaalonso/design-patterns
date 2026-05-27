namespace Decorator.Bebidas;

/// <summary>
/// Abstract decorator — wraps a bebida and delegates to it.
/// Every concrete decorator extends this.
/// </summary>
public abstract class Condimento : IBebida
{
    protected readonly IBebida Bebida;

    protected Condimento(IBebida bebida)
    {
        Bebida = bebida;
    }

    public virtual string Descripcion => Bebida.Descripcion;
    public virtual decimal Costo => Bebida.Costo;
}
