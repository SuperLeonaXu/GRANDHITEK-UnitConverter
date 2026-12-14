using UnitConverter.Core.Catalogue;
using UnitConverter.Core.Conversion;
using UnitConverter.Core.Domain;
using UnitConverter.Core.Errors;
using UnitConverter.Core.Registry;

namespace UnitConverter.Tests;

public class ConversionTests
{
    private readonly UnitRegistry registry = new(DefaultCatalogue.Providers);
    private readonly IUnitConverter converter = new Core.Conversion.UnitConverter();

    [Fact]
    public void MetresToFeetRetainsFullPrecision()
    {
        var service = new ConversionService(registry, converter);
        AssertClose(10.0 / (12 * 0.0254), service.Convert(10, "m", "ft").ConvertedValue);
    }

    [Theory]
    [InlineData("m")]
    [InlineData("ft")]
    public void ResolvesExpectedLengthSymbols(string symbol)
    {
        var unit = registry.GetBySymbol(symbol);
        Assert.Equal(symbol, unit.Symbol);
        Assert.Same(Quantities.Length, unit.Quantity);
        Assert.Equal(new Dimension(1), unit.Quantity.Dimension);
    }

    [Theory]
    [InlineData("M")]
    [InlineData("in")]
    public void RejectsUnregisteredSymbols(string symbol)
    {
        Assert.Throws<UnknownUnitException>(() => registry.GetBySymbol(symbol));
    }

    public static TheoryData<string, string> LengthPairs()
    {
        var pairs = new TheoryData<string, string>();
        var units = DefaultCatalogue.Providers.SelectMany(provider => provider.Units).ToArray();
        foreach (var from in units)
        foreach (var to in units.Where(unit => unit.Quantity == from.Quantity))
            pairs.Add(from.Symbol, to.Symbol);
        return pairs;
    }

    [Theory]
    [MemberData(nameof(LengthPairs))]
    public void RegisteredUnitsRoundTrip(string source, string target)
    {
        var from = registry.GetBySymbol(source);
        var to = registry.GetBySymbol(target);
        double converted = converter.Convert(10, from, to);
        AssertClose(10, converter.Convert(converted, to, from));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void RejectsInvalidLinearFactors(double factor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LinearConversion(factor));
    }

    [Fact]
    public void RejectsNonFiniteInput()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            converter.Convert(double.NaN, LengthUnits.Metre, LengthUnits.Foot));
    }

    private static void AssertClose(double expected, double actual)
    {
        Assert.True(double.IsFinite(actual), $"Non-finite result: {actual}");
        double tolerance = Math.Max(1e-12, Math.Abs(expected) * 1e-12);
        Assert.True(Math.Abs(actual - expected) <= tolerance,
            $"Expected {expected:R}, got {actual:R}; tolerance {tolerance:R}");
    }
}
