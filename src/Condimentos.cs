namespace Decorator.Bebidas;

/// <summary>
/// Concrete decorator — adds milk to a drink.
/// </summary>
public class ConLeche : Condimento
{
    public ConLeche(IBebida bebida) : base(bebida) { }

    public override string Descripcion => $"{Bebida.Descripcion}, con Leche";
    public override decimal Costo => Bebida.Costo + 0.50m;
}

/// <summary>
/// Concrete decorator — adds mocha.
/// </summary>
public class ConMoca : Condimento
{
    public ConMoca(IBebida bebida) : base(bebida) { }

    public override string Descripcion => $"{Bebida.Descripcion}, con Moca";
    public override decimal Costo => Bebida.Costo + 0.35m;
}

/// <summary>
/// Concrete decorator — adds chocolate.
/// </summary>
public class ConCacao : Condimento
{
    public ConCacao(IBebida bebida) : base(bebida) { }

    public override string Descripcion => $"{Bebida.Descripcion}, con Cacao";
    public override decimal Costo => Bebida.Costo + 0.20m;
}

/// <summary>
/// Concrete decorator — adds whipped cream.
/// </summary>
public class ConCrema : Condimento
{
    public ConCrema(IBebida bebida) : base(bebida) { }

    public override string Descripcion => $"{Bebida.Descripcion}, con Crema";
    public override decimal Costo => Bebida.Costo + 0.25m;
}
