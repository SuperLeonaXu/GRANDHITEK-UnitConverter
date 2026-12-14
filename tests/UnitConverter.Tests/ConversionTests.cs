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

    [Theory]
    [InlineData(10, "m", "ft", 10.0 / (12 * 0.0254))]
    [InlineData(10, "m", "in", 10.0 / 0.0254)]
    [InlineData(1, "ft", "in", 12)]
    [InlineData(1, "in", "m", 0.0254)]
    [InlineData(1, "cm", "m", 0.01)]
    [InlineData(1, "mm", "m", 0.001)]
    [InlineData(1, "lb", "kg", 0.45359237)]
    [InlineData(1, "kg", "g", 1000)]
    public void ConvertsKnownValuesAtFullPrecision(double value, string from, string to, double expected)
    {
        var service = new ConversionService(registry, converter);
        AssertClose(expected, service.Convert(value, from, to).ConvertedValue);
    }

    [Theory]
    [InlineData("m")]
    [InlineData("cm")]
    [InlineData("mm")]
    [InlineData("in")]
    [InlineData("ft")]
    public void ResolvesExpectedLengthSymbols(string symbol)
    {
        var unit = registry.GetBySymbol(symbol);
        Assert.Equal(symbol, unit.Symbol);
        Assert.Same(Quantities.Length, unit.Quantity);
        Assert.Equal(new Dimension(1), unit.Quantity.Dimension);
    }

    [Theory]
    [InlineData("kg")]
    [InlineData("g")]
    [InlineData("lb")]
    public void ResolvesExpectedMassSymbols(string symbol)
    {
        var unit = registry.GetBySymbol(symbol);
        Assert.Equal(symbol, unit.Symbol);
        Assert.Same(Quantities.Mass, unit.Quantity);
        Assert.Equal(new Dimension(MassExponent: 1), unit.Quantity.Dimension);
    }

    [Fact]
    public void RejectsDistinctQuantitiesEvenWithIdenticalNamesAndDimensions()
    {
        var otherLength = new Quantity("Length", "l", Dimension.Length);
        var otherUnit = new Unit("other metre", "other", otherLength, new LinearConversion(1));

        Assert.Throws<IncompatibleUnitsException>(() => converter.Convert(1, LengthUnits.Metre, otherUnit));
    }

    [Fact]
    public void IncompatibleConversionNamesBothUnitsAndQuantities()
    {
        var service = new ConversionService(registry, converter);
        var error = Assert.Throws<IncompatibleUnitsException>(() => service.Convert(10, "m", "kg"));
        Assert.Contains("metre (m, Length)", error.Message);
        Assert.Contains("kilogram (kg, Mass)", error.Message);
    }

    [Theory]
    [InlineData("M")]
    [InlineData("Mm")]
    public void RejectsUnregisteredSymbols(string symbol)
    {
        Assert.Throws<UnknownUnitException>(() => registry.GetBySymbol(symbol));
    }

    public static TheoryData<string, string> CompatiblePairs()
    {
        var pairs = new TheoryData<string, string>();
        var units = DefaultCatalogue.Providers.SelectMany(provider => provider.Units).ToArray();
        foreach (var from in units)
        foreach (var to in units.Where(unit => unit.Quantity == from.Quantity))
            pairs.Add(from.Symbol, to.Symbol);
        return pairs;
    }

    [Theory]
    [MemberData(nameof(CompatiblePairs))]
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
