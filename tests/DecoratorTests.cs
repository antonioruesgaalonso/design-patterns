using Decorator.Bebidas;
using Xunit;
using Xunit.Abstractions;

namespace Decorator.Bebidas.Tests;

public class DecoratorTests
{
    private readonly ITestOutputHelper _output;

    public DecoratorTests(ITestOutputHelper output)
    {
        _output = output;
    }

    // ─── Concrete component tests ───────────────────────────────

    [Fact]
    public void Espresso_TieneDescripcionYCostoCorrecto()
    {
        var bebida = new Espresso();

        Assert.Equal("Espresso", bebida.Descripcion);
        Assert.Equal(1.99m, bebida.Costo);
    }

    [Fact]
    public void CafeNegro_TieneDescripcionYCostoCorrecto()
    {
        var bebida = new CafeNegro();

        Assert.Equal("Cafe Negro", bebida.Descripcion);
        Assert.Equal(1.49m, bebida.Costo);
    }

    [Fact]
    public void Capuccino_TieneDescripcionYCostoCorrecto()
    {
        var bebida = new Capuccino();

        Assert.Equal("Capuccino", bebida.Descripcion);
        Assert.Equal(2.49m, bebida.Costo);
    }

    // ─── Single decorator tests ──────────────────────────────────

    [Fact]
    public void ConLeche_AnadeCostoCorrecto()
    {
        IBebida bebida = new ConLeche(new Espresso());

        Assert.Equal(2.49m, bebida.Costo);       // 1.99 + 0.50
        Assert.Contains("Leche", bebida.Descripcion);
    }

    [Fact]
    public void ConMoca_AnadeCostoCorrecto()
    {
        IBebida bebida = new ConMoca(new Espresso());

        Assert.Equal(2.34m, bebida.Costo);       // 1.99 + 0.35
        Assert.Contains("Moca", bebida.Descripcion);
    }

    [Fact]
    public void ConCacao_AnadeCostoCorrecto()
    {
        IBebida bebida = new ConCacao(new CafeNegro());

        Assert.Equal(1.69m, bebida.Costo);       // 1.49 + 0.20
        Assert.Contains("Cacao", bebida.Descripcion);
    }

    [Fact]
    public void ConCrema_AnadeCostoCorrecto()
    {
        IBebida bebida = new ConCrema(new Capuccino());

        Assert.Equal(2.74m, bebida.Costo);       // 2.49 + 0.25
        Assert.Contains("Crema", bebida.Descripcion);
    }

    // ─── Stacked decorator tests ─────────────────────────────────

    [Fact]
    public void DecoradoresApilados_CalculanCostoCorrecto()
    {
        // Espresso + Moca + Leche = 1.99 + 0.35 + 0.50 = 2.84
        IBebida bebida = new ConLeche(new ConMoca(new Espresso()));

        Assert.Equal(2.84m, bebida.Costo);
    }

    [Fact]
    public void DecoradoresApilados_IncluyenTodasLasDescripciones()
    {
        IBebida bebida = new ConLeche(new ConMoca(new Espresso()));

        var desc = bebida.Descripcion;
        Assert.Contains("Espresso", desc);
        Assert.Contains("Moca", desc);
        Assert.Contains("Leche", desc);
    }

    [Fact]
    public void CuatroDecoradores_CalculanCostoCorrecto()
    {
        // Capuccino + Cacao + Crema + Leche = 2.49 + 0.20 + 0.25 + 0.50 = 3.44
        IBebida bebida = new ConLeche(new ConCrema(new ConCacao(new Capuccino())));

        Assert.Equal(3.44m, bebida.Costo);
    }

    [Fact]
    public void ConstruccionPasoAPaso_MismoResultado()
    {
        // Build step by step
        IBebida paso = new CafeNegro();
        paso = new ConMoca(paso);
        paso = new ConLeche(paso);
        paso = new ConCacao(paso);

        // 1.49 + 0.35 + 0.50 + 0.20 = 2.54
        Assert.Equal(2.54m, paso.Costo);
    }

    // ─── Open/Closed Principle ───────────────────────────────────

    [Fact]
    public void ComponenteBase_NoRequeridoModificacion()
    {
        // A new decorator can be added without changing Espresso,
        // CafeNegro, or Capuccino. The interface IBebida is stable.
        var bebida = new Espresso();
        Assert.NotNull(bebida.Descripcion);
        Assert.True(bebida.Costo > 0);
    }

    // ─── Decorator pattern verification ──────────────────────────

    [Fact]
    public void Condimento_DelegaAComponteNoModificado()
    {
        // When a decorator is created but its subclass doesn't
        // override, it should delegate to the wrapped object.
        var baseBebida = new Espresso();
        var decorador = new ConMoca(baseBebida);

        // ConMoca overrides, so cost changes
        Assert.NotEqual(baseBebida.Costo, decorador.Costo);
        Assert.True(decorador.Costo > baseBebida.Costo);
    }
}
