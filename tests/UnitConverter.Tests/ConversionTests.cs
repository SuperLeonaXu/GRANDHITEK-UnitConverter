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
    [InlineData(0, "°C", "K", 273.15)]
    [InlineData(0, "°C", "°F", 32)]
    [InlineData(32, "°F", "°C", 0)]
    [InlineData(100, "°C", "°F", 212)]
    [InlineData(212, "°F", "K", 373.15)]
    [InlineData(-40, "°C", "°F", -40)]
    [InlineData(10, "°C", "°F", 50)]
    [InlineData(0, "K", "°C", -273.15)]
    [InlineData(-1, "K", "°C", -274.15)]
    [InlineData(1, "bar", "Pa", 100000)]
    [InlineData(1, "mbar", "Pa", 100)]
    [InlineData(1, "atm", "Pa", 101325)]
    [InlineData(760, "Torr", "atm", 1)]
    [InlineData(1, "psi", "Pa", 6894.757293168361)]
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

    [Theory]
    [InlineData("K")]
    [InlineData("°C")]
    [InlineData("°F")]
    public void ResolvesExpectedTemperatureSymbols(string symbol)
    {
        var unit = registry.GetBySymbol(symbol);
        Assert.Equal(symbol, unit.Symbol);
        Assert.Same(Quantities.Temperature, unit.Quantity);
        Assert.Equal(new Dimension(TemperatureExponent: 1), unit.Quantity.Dimension);
    }

    [Theory]
    [InlineData("Pa")]
    [InlineData("bar")]
    [InlineData("mbar")]
    [InlineData("atm")]
    [InlineData("Torr")]
    [InlineData("psi")]
    public void ResolvesExpectedPressureSymbols(string symbol)
    {
        var unit = registry.GetBySymbol(symbol);
        Assert.Equal(symbol, unit.Symbol);
        Assert.Same(Quantities.Pressure, unit.Quantity);
    }

    [Fact]
    public void PressureHasMassPerLengthPerTimeSquaredDimension()
    {
        Assert.Equal(new Dimension(LengthExponent: -1, MassExponent: 1, TimeExponent: -2),
            Quantities.Pressure.Dimension);
    }

    [Fact]
    public void DimensionArithmeticCombinesAllSevenExponents()
    {
        var left = new Dimension(1, 2, 3, 4, 5, 6, 7);
        var right = new Dimension(2, -3, 4, -5, 6, -7, 8);

        Assert.Equal(new Dimension(3, -1, 7, -1, 11, -1, 15), left.Multiply(right));
        Assert.Equal(new Dimension(-1, 5, -1, 9, -1, 13, -1), left.Divide(right));
        Assert.Equal(new Dimension(-4, 6, -8, 10, -12, 14, -16), right.Pow(-2));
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
        var registry = new UnitRegistry(DefaultCatalogue.Providers);
        foreach (var quantity in registry.Quantities)
        {
            var units = registry.GetUnits(quantity);
            foreach (var from in units)
            foreach (var to in units)
                pairs.Add(from.Symbol, to.Symbol);
        }
        return pairs;
    }

    [Theory]
    [MemberData(nameof(CompatiblePairs))]
    public void RegisteredUnitsRoundTrip(string source, string target)
    {
        var from = registry.GetBySymbol(source);
        var to = registry.GetBySymbol(target);
        foreach (double value in new[] { 0.0, 10.0 })
        {
            double converted = converter.Convert(value, from, to);
            AssertClose(value, converter.Convert(converted, to, from));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void RejectsInvalidLinearFactors(double factor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LinearConversion(factor));
    }

    [Theory]
    [InlineData(0, 1, "factor")]
    [InlineData(double.NaN, 1, "factor")]
    [InlineData(double.PositiveInfinity, 1, "factor")]
    [InlineData(1, double.NaN, "offset")]
    [InlineData(1, double.NegativeInfinity, "offset")]
    public void RejectsInvalidAffineParameters(double factor, double offset, string parameter)
    {
        Assert.Throws<ArgumentOutOfRangeException>(parameter, () => new AffineConversion(factor, offset));
    }

    [Fact]
    public void RejectsDuplicateSymbolsAtRegistration()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            new UnitRegistry([new LengthUnits(), new LengthUnits()]));
        Assert.Contains("'m'", error.Message);
    }

    [Theory]
    [InlineData("bar", "Pa", "base value")]
    [InlineData("m", "mm", "result")]
    public void OverflowIdentifiesBothSymbolsAndStage(string source, string target, string stage)
    {
        var from = registry.GetBySymbol(source);
        var to = registry.GetBySymbol(target);
        var error = Assert.Throws<OverflowException>(() => converter.Convert(double.MaxValue, from, to));
        Assert.Contains($"{source} to {target}: {stage} out of range", error.Message);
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
