namespace Decorator.Bebidas;

/// <summary>
/// Component interface — the contract that both concrete components
/// and decorators implement.
/// </summary>
public interface IBebida
{
    string Descripcion { get; }
    decimal Costo { get; }
}
