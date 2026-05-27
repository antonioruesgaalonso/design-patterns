namespace Decorator.Bebidas;

/// <summary>
/// Concrete component — a base drink with no decorators.
/// </summary>
public class Espresso : IBebida
{
    public string Descripcion => "Espresso";
    public decimal Costo => 1.99m;
}

/// <summary>
/// Another concrete component.
/// </summary>
public class CafeNegro : IBebida
{
    public string Descripcion => "Cafe Negro";
    public decimal Costo => 1.49m;
}

/// <summary>
/// Yet another concrete component.
/// </summary>
public class Capuccino : IBebida
{
    public string Descripcion => "Capuccino";
    public decimal Costo => 2.49m;
}
