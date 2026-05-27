using Decorator.Bebidas;

/// <summary>
/// Decorator Pattern — GoF Structural
///
/// Dynamic addition of responsibilities to an object without
/// modifying its class. Compose decorators at runtime.
///
/// Components:
///   IBebida       — Component interface
///   Espresso      — Concrete component
///   Condimento    — Abstract decorator
///   ConLeche      — Concrete decorator
///
/// Usage: wrap a beverage with as many decorators as you like.
/// </summary>
internal static class Program
{
    internal static void Main()
    {
        Console.WriteLine("=== DECORATOR PATTERN ===\n");

        // Plain component — no decorators
        var simple = new Espresso();
        Mostrar(simple);

        // Decorated: Espresso + Moca + Leche
        var complejo = new ConLeche(new ConMoca(new Espresso()));
        Mostrar(complejo);

        // Decorated: Capuccino + Cacao + Crema + Leche
        var festivo = new ConLeche(new ConCrema(new ConCacao(new Capuccino())));
        Mostrar(festivo);

        // Demo: building step-by-step (same result as nesting)
        IBebida paso = new CafeNegro();
        paso = new ConMoca(paso);
        paso = new ConLeche(paso);
        paso = new ConCacao(paso);
        Mostrar(paso, label: "Café Negro (construido paso a paso)");

        Console.WriteLine("\n=== FIN ===");
    }

    private static void Mostrar(IBebida bebida, string? label = null)
    {
        var nombre = label ?? bebida.Descripcion;
        Console.WriteLine($"  {nombre}");
        Console.WriteLine($"    Descripcion: {bebida.Descripcion}");
        Console.WriteLine($"    Costo:       ${bebida.Costo:F2}\n");
    }
}
